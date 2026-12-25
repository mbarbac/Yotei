using static System.ConsoleColor;
namespace Runner;

// ========================================================
public class MenuPackage : ConsoleMenu.Entry
{
    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    public override string Headline() => "Manage Packages";

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    public override void Execute()
    {
        var root = Program.GetSolutionDirectory();

        int position = 0; do
        {
            var projects = Program.FindProjects(root);
            projects = [.. projects.Where(x => x.GetVersion(out _))];
            if (projects.Count == 0)
            { Console.WriteLineEx(true, Red, "Cannot find any project"); return; }

            var menu = new ConsoleMenu { ToDebug = Program.ToDebug, Timeout = Program.Timeout }
            .Add(new("Exit"))
            .AddRange(projects.Select(x => new ProjectEntry(x)));

            Console.PreventBufferOverflow(menu.Count + 5);
            Console.WriteLineEx(true);
            Console.WriteLineEx(true, Green, Program.FatSeparator);
            Console.WriteLineEx(true, Green, Headline());
            Console.WriteLineEx(true);

            if (position >= menu.Count) position = 0;
            position = menu.RunVertical(position);
            if (position > 0) menu[position].Execute();
        }
        while (position > 0);
    }
}

// ========================================================
public class ProjectEntry(ProjectFile Project) : ConsoleMenu.Entry
{
    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    public override string Headline() => Project.ToString();

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    public override void Execute()
    {
        Console.WriteLineEx(true);
        Console.WriteLineEx(true, Green, Program.FatSeparator);
        Console.WriteEx(true, Yellow, "Package: ");
        Console.WriteLineEx(true, Headline());

        if (!Project.IsPackable())
        {
            Console.WriteLineEx(true, Red, "Project is not packable.");
            return;
        }

        Console.WriteLineEx(true);
        Console.WriteLineEx(true, Green, "Introduce new increased versions or blank to ignore...");
        Console.WriteLineEx(true);
        var develop = CaptureDevelopVersion();
        var local = CaptureLocalVersion(develop);
        var release = CaptureReleaseVersion();

        if (develop.IsEmpty && local.IsEmpty && release.IsEmpty) return;
        Console.WriteLineEx(true);
        Console.WriteEx(true, Green, "Do you want to proceed? ");
        if (!Program.CaptureYesNo(false)) return;

        var data = new WorkingData(Project, develop, local, release);
        data.Execute();
    }

    /// <summary>
    /// Invoked to capture the develop version.
    /// </summary>
    SemanticVersion CaptureDevelopVersion()
    {
        if (!Project.GetVersion(out var value))
            Console.WriteLineEx(true, Red, "Cannot obtain the develop version.");

        Console.WriteEx(true, Green, "Develop: ");
        var temp = value is null || value.IsEmpty ? null : value.ToString(true);
        SemanticVersion version = Console.EditLineEx(true, temp) ?? "";
        return version;
    }

    /// <summary>
    /// Invoked to capture the local version.
    /// </summary>
    static SemanticVersion CaptureLocalVersion(SemanticVersion develop)
    {
        var value = develop;
        if (!value.IsEmpty && value.PreRelease.IsEmpty)
            value = value with { PreRelease = "v0001" };

        Console.WriteEx(true, Green, "Local:   ");
        var temp = value is null || value.IsEmpty ? null : value.ToString(true);
        SemanticVersion version = Console.EditLineEx(true, temp) ?? "";
        return version;
    }

    /// <summary>
    /// Invoked to capture the release version.
    /// </summary>
    SemanticVersion CaptureReleaseVersion()
    {
        var nuget = NuGet.GetLatestVersion(Project.Name, includePreRelease: true);
        if (nuget is null) Console.WriteLineEx(true, Magenta, "Cannot obtain NuGet version.");

        var value = nuget is null ? new() : new SemanticVersion(nuget);
        while (true)
        {
            Console.WriteEx(true, Green, "Release: ");
            var temp = value is null || value.IsEmpty ? null : value.ToString(true);
            SemanticVersion version =  Console.EditLineEx(true, temp) ?? "";

            if (!version.IsEmpty)
            {
                if (!value!.IsEmpty && version <= value)
                {
                    Console.WriteLineEx(true, Red, "Value is less than or equal the previous one.");
                    Console.WriteEx(true, Red, "Do you want to continue? ");
                    if (!Program.CaptureYesNo(false)) continue;
                }
            }
            return version;
        }
    }

    // ----------------------------------------------------

    /// <summary>
    /// Invoked to process the given project.
    /// </summary>
    record WorkingData(
        ProjectFile Project,
        SemanticVersion Develop, SemanticVersion Local, SemanticVersion Release)
    {
        public BackupMaster Backup { get; } = new();
        public List<ProjectFile> ToSave { get; } = [];
        public bool Errors = false;
        SemanticVersion OldVersion = new();

        /// <summary>
        /// Invoked to start processing the project.
        /// </summary>
        public void Execute()
        {
            if (!Project.GetVersion(out OldVersion!))
            {
                Console.WriteLineEx(true, Red, "Cannot capture current version.");
                return;
            }

            // This project is to be protected and finally saved...
            Backup.Add(Project);
            ToSave.Add(Project);

            try
            {
                // Processing...
                if (!Release.IsEmpty)
                {
                    CompileAndPush(this, BuildMode.Release);
                    ChangeReferences(this, BuildMode.Release);
                }
                if (!Local.IsEmpty)
                {
                    CompileAndPush(this, BuildMode.Local);
                    ChangeReferences(this, BuildMode.Local);
                }
                if (!Develop.IsEmpty)
                {
                    CompileAndPush(this, BuildMode.Develop);
                }

                // Set develop version...
                Project.UpdateVersion(!Develop.IsEmpty ? Develop : OldVersion);

                // Saving modifications...
                if (!Errors)
                    foreach (var item in ToSave) item.SaveToDisk();
            }
            catch (Exception e)
            {
                Console.WriteLineEx(true);
                Console.WriteLineEx(true, Green, Program.SlimSeparator);
                Console.WriteLineEx(true, Red, e.ToDisplayString());
                Errors = true;
            }
            finally
            {
                // Reverting to previous state...
                if (Errors)
                {
                    Console.WriteLineEx(true);
                    Console.WriteLineEx(true, Green, Program.SlimSeparator);
                    Console.WriteLineEx(true, Green, "Reverting to previous state...");
                    Backup.Restore(display: true);
                }
            }
        }

        /// <summary>
        /// Obtains the effective version for the given build mode.
        /// </summary>
        public SemanticVersion GetVersion(BuildMode mode) => mode switch
        {
            BuildMode.Develop => Develop,
            BuildMode.Local => Local,
            BuildMode.Release => Release,
            _ => throw new UnExpectedException()
        };
    }

    // ----------------------------------------------------

    /// <summary>
    /// Invoked to build and push the package for the given mode.
    /// </summary>
    static void CompileAndPush(WorkingData data, BuildMode mode)
    {
        Console.WriteLineEx(true);
        Console.WriteLineEx(true, Green, Program.SlimSeparator);
        Console.WriteEx(true, Green, "Compiling and Push for Mode: ");
        Console.WriteLineEx(true, mode.ToString());

        // Setting working version...
        Console.WriteLineEx(true);
        Console.WriteLineEx(true, Green, "Setting working version...");
        var version = data.GetVersion(mode);
        if (!data.Project.UpdateVersion(version)) throw new UnExpectedException("Cannot update project.");
        data.Project.SaveToDisk();

        // Clearing old package files...
        Console.WriteLineEx(true);
        Console.WriteLineEx(true, Green, "Clearing old package files...");
        NuGet.GetFiles(data.Project, out var regulars, out var symbols);
        NuGet.DeleteFiles(regulars);
        NuGet.DeleteFiles(symbols);

        // Compiling...
        Console.WriteLineEx(true);
        Console.WriteLineEx(true, Green, "Compiling...");
        var name = Path.GetFileName(data.Project.FullName);
        var dir = Path.GetDirectoryName(data.Project.FullName);
        var result = SysCommand.Execute("dotnet", $"build -c {mode} {name}", dir);
        if (result != 0) throw new UnExpectedException("Error while compiling package.");

        // Pushing...
        if (mode == BuildMode.Develop) return;

        Console.WriteLineEx(true);
        Console.WriteLineEx(true, Green, "Pushing...");
        Console.WriteEx(true, Yellow, "Do you want to push? ");
        if (!Program.CaptureYesNo(false)) return;

        NuGet.GetFiles(data.Project, out regulars, out _);
        if (regulars.Count == 0) throw new UnExpectedException("No package files are created.");

        var file = regulars[0];
        var cmd = mode switch
        {
            BuildMode.Local => $"nuget push {file} -s {Program.LocalRepoSource}",
            BuildMode.Release => $"nuget push {file} -s https://nuget.org",
            _ => throw new UnExpectedException($"Invalid push mode: {mode}")
        };
        result = SysCommand.Execute("dotnet", cmd, file.DirectoryName);
        if (result != 0) throw new UnExpectedException("Error while pushing package.");
    }

    // ----------------------------------------------------

    /// <summary>
    /// Invoked to change the references to this package in other projects.
    /// </summary>
    static void ChangeReferences(WorkingData data, BuildMode mode)
    {
        Console.WriteLineEx(true);
        Console.WriteLineEx(true, Green, "Update References...");

        var root = Program.GetSolutionDirectory();
        var items = Program.FindProjects(root);
        var updated = data.GetVersion(mode);
        var state = BuildMode.Develop;

        // Processing all projects under the solution...
        foreach (var item in items)
        {
            if (data.Project.NameAndExtension == item.NameAndExtension) continue;
            if (!data.Backup.Contains(item)) data.Backup.Add(item);

            var done = false;
            foreach (var line in item)
            {
                RollingState(line, ref state);
                if (!line.GetNuPackageName(out var name)) continue;
                if (!line.GetNuPackageVersion(out var version)) continue;
                if (string.Compare(data.Project.Name, name, ignoreCase: true) != 0) continue;

                if (state == mode)
                {
                    Console.WriteEx(true, Yellow, item.Name);
                    line.UpdateNuPackageVersion(updated);
                    done = true;
                }
            }
            if (done) item.SaveToDisk();
        }
        Console.WriteLineEx(true);
    }

    /// <summary>
    /// Updates the file processing state.
    /// </summary>
    static void RollingState(string line, ref BuildMode state)
    {
        // Entering..
        if (line.Contains("<ItemGroup") &&
            line.Contains("Condition") &&
            line.Contains("'$(Configuration)'=="))
        {
            if (line.Contains("Debug")) { state = BuildMode.Develop; return; }
            if (line.Contains("Local")) { state = BuildMode.Local; return; }
            if (line.Contains("Release")) { state = BuildMode.Release; return; }
        }

        // Exiting...
        if (line.Contains("</ItemGroup>")) state = BuildMode.Develop;
    }
}