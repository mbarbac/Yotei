using static Yotei.Tools.ConsoleExtensions;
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
        int position = 0; do
        {
            var root = Program.GetSolutionDirectory();
            var projects = Program.FindProjects(root);
            projects = [.. projects.Where(x => x.GetVersion(out _))];
            if (projects.Count == 0)
            { WriteLineEx(true, Red, "Cannot find any project."); return; }

            var menu = new ConsoleMenu { ToDebug = Program.ToDebug, Timeout = Program.Timeout }
            .Add(new("Exit"))
            .AddRange(projects.Select(x => new Package(x)));

            PreventBufferOverflow(menu.Count + 5);
            WriteLineEx(true);
            WriteLineEx(true, Green, Program.FatSeparator);
            WriteLineEx(true, Green, Headline());
            WriteLineEx(true);

            if (position >= menu.Count) position = 0;
            position = menu.RunVertical(position);
            if (position > 0) menu[position].Execute();
        }
        while (position > 0);
    }
}

// ========================================================
public class Package(ProjectFile Project) : ConsoleMenu.Entry
{
    SemanticVersion OldVersion = null!;
    BackupMaster Backup = null!;
    bool Errors = false;

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    public override string Headline() => Project.ToString();

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    public override void Execute()
    {
        if (!Project.IsPackable())
        { WriteLineEx(true, Red, "Project is not packable."); return; }

        if (!Project.GetVersion(out OldVersion!))
        { WriteLineEx(true, Red, "Cannot capture current version."); return; }

        int position = 0; do
        {
            WriteLineEx(true);
            WriteLineEx(true, Green, Program.SlimSeparator);
            WriteLineEx(true, Headline());
            WriteLineEx(true);
            WriteLineEx(true, Green, "Please select build mode: ");
            WriteLineEx(true);

            var menu = new ConsoleMenu { ToDebug = Program.ToDebug, Timeout = Program.Timeout }
            .Add(new("Exit"))
            .Add(new("Develop"))
            .Add(new("Local"))
            .Add(new("Release"));

            position = menu.RunVertical(position); switch (position)
            {
                case 1: Execute(BuildMode.Develop); break;
                case 2: Execute(BuildMode.Local); break;
                case 3: Execute(BuildMode.Release); break;
            }
        }
        while (position > 0);
    }

    /// <summary>
    /// Executes for the given build mode.
    /// </summary>
    public void Execute(BuildMode mode)
    {
        // Capture the working version...
        WriteLineEx(true);
        WriteEx(true, Green, mode.ToString()); WriteEx(true, Green, ": ");

        var version = GetInitialVersion(mode);
        var value = EditLineEx(true, version.IsEmpty ? null : version.ToString(patch: true));
        if (value is null || value.IsEmpty) return;
        version = new SemanticVersion(value);

        Backup = new(); Backup.Add(Project);
        Errors = false;
        try
        {
            CompileAndPush(mode, version);
            UpdateReferences(mode, version);

            if (mode != BuildMode.Develop) // Because previous methods modify version...
            {
                Project.UpdateVersion(OldVersion);
                Project.SaveToDisk();
            }
        }
        catch (Exception e)
        {
            WriteLineEx(true);
            WriteLineEx(true, Green, Program.SlimSeparator);
            WriteLineEx(true, Red, e.ToDisplayString());
            Errors = true;
        }
        finally
        {
            if (Errors)
            {
                WriteLineEx(true);
                WriteLineEx(true, Green, Program.SlimSeparator);
                WriteLineEx(true, Green, "Reverting to previous state...");
                Backup.Restore(display: true);
            }
        }
    }

    /// <summary>
    /// Invoked to obtain the initial working version.
    /// </summary>
    SemanticVersion GetInitialVersion(BuildMode mode)
    {
        if (mode == BuildMode.Develop)
        {
            if (Project.GetVersion(out var version)) return version;
            WriteLineEx(true, Red, "Cannot obtain develop version.");
        }
        if (mode == BuildMode.Local)
        {
            if (Project.GetVersion(out var version)) return version;
            WriteLineEx(true, Red, "Cannot obtain local version.");
        }
        if (mode == BuildMode.Release)
        {
            var nuget = NuGet.GetLatestVersion(Project.Name, includePreRelease: true);
            if (nuget is null) WriteLineEx(true, Red, "Cannot obtain latest NuGet version.");
            else return new SemanticVersion(nuget);
        }
        throw new UnExpectedException();
    }

    /// <summary>
    /// Invoked to compile the package.
    /// </summary>
    void CompileAndPush(BuildMode mode, SemanticVersion version)
    {
        WriteLineEx(true);
        WriteLineEx(true, Green, "Setting working version...");
        if (!Project.UpdateVersion(version)) throw new UnExpectedException("Cannot update project's version.");
        Project.SaveToDisk();

        WriteLineEx(true);
        WriteLineEx(true, Green, "Clearing old package files...");
        NuGet.GetFiles(Project, out var regulars, out var symbols);
        NuGet.DeleteFiles(regulars);
        NuGet.DeleteFiles(symbols);

        WriteLineEx(true);
        WriteLineEx(true, Green, "Compiling...");
        var name = Path.GetFileName(Project.FullName);
        var dir = Path.GetDirectoryName(Project.FullName);
        var result = SysCommand.Execute("dotnet", $"build -c {mode} {name}", dir);
        if (result != 0) throw new UnExpectedException("Error while compiling package.");

        if (mode == BuildMode.Develop) return;

        WriteLineEx(true);
        WriteEx(true, Green, "Do you want to push package? ");
        if (!Program.CaptureYesNo()) return;

        NuGet.GetFiles(Project, out regulars, out _);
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

    /// <summary>
    /// Invoked to change the package references in other projects in the solution.
    /// </summary>
    void UpdateReferences(BuildMode mode, SemanticVersion version)
    {
        if (mode == BuildMode.Develop) return;

        WriteLineEx(true);
        WriteLineEx(true, Green, "Updating references...");
        WriteLineEx(true);

        var root = Program.GetSolutionDirectory();
        var files = Program.FindProjects(root);
        var state = BuildMode.Develop;

        // All files under the solution...
        foreach (var file in files)
        {
            if (Project.NameAndExtension == file.NameAndExtension) continue;
            if (!Backup.Contains(file)) Backup.Add(file);

            var done = false; foreach (var line in file)
            {
                RollingState(line, ref state);
                if (!line.GetNuPackageName(out var name)) continue;
                if (!line.GetNuPackageVersion(out _)) continue;
                if (string.Compare(Project.Name, name, ignoreCase: true) != 0) continue;

                if (state == mode)
                {
                    WriteLineEx(true, Yellow, file.Name);
                    line.UpdateNuPackageVersion(version);
                    done = true;
                }
            }
            if (done) file.SaveToDisk();
        }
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