using Gnome.Models.Game;
using Gnome.VDF;

namespace Gnome.Services.Game;

/// <summary>
/// Locates and inspects Nuclear Option installations.
/// </summary>
public sealed class GameLocator : IGameLocator
{
    private const string SteamAppId = "2168680";
    private const string GameExecutableName = "NuclearOption";

    /// <inheritdoc />
    public async Task<GameInstallation?> LocateAsync(CancellationToken cancellationToken = default)
    {
        var steamRoots = GetSteamRoots();

        for (var i = 0; i < steamRoots.Count; i++)
        {
            var libraries = await GetLibraryPathsAsync(steamRoots[i], cancellationToken);

            for (var j = 0; j < libraries.Count; j++)
            {
                var game = await TryGetGameFromLibraryAsync(libraries[j], cancellationToken);
                if (game is not null)
                    return game;
            }
        }

        return null;
    }

    /// <inheritdoc />
    public Task<GameInstallation?> InspectAsync(string path, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(Inspect(path));
    }

    private static async Task<IReadOnlyList<string>> GetLibraryPathsAsync(
        string steamRoot,
        CancellationToken cancellationToken)
    {
        var paths = new List<string> { steamRoot };
        var vdfPath = Path.Combine(steamRoot, "steamapps", "libraryfolders.vdf");

        if (!File.Exists(vdfPath))
            return paths;

        var text = await File.ReadAllTextAsync(vdfPath, cancellationToken);
        var root = VdfParser.Parse(text);
        var libraryFolders = root.GetNode("libraryfolders");

        if (libraryFolders is null)
            return paths;

        foreach (var pair in libraryFolders.Values)
        {
            var path = pair.Value switch
            {
                string value => value,
                VdfNode node => node.GetString("path"),
                _ => null,
            };

            if (!string.IsNullOrWhiteSpace(path) && !ContainsPath(paths, path))
                paths.Add(path);
        }

        return paths;
    }

    private static async Task<GameInstallation?> TryGetGameFromLibraryAsync(
        string libraryPath,
        CancellationToken cancellationToken)
    {
        var manifestPath = Path.Combine(libraryPath, "steamapps", $"appmanifest_{SteamAppId}.acf");

        if (!File.Exists(manifestPath))
            return null;

        var text = await File.ReadAllTextAsync(manifestPath, cancellationToken);
        var root = VdfParser.Parse(text);
        var appState = root.GetNode("AppState");
        var installDir = appState?.GetString("installdir");

        if (string.IsNullOrWhiteSpace(installDir))
            return null;

        var gameRoot = Path.Combine(libraryPath, "steamapps", "common", installDir);
        return Inspect(gameRoot);
    }

    private static GameInstallation? Inspect(string path)
    {
        var root = File.Exists(path) ? Path.GetDirectoryName(path) : path;

        if (string.IsNullOrWhiteSpace(root))
            return null;

        var executablePath = FindExecutable(root);

        if (executablePath is null)
            return null;

        var executableName = Path.GetFileNameWithoutExtension(executablePath);
        var dataPath = Path.Combine(root, $"{executableName}_Data");
        var managedPath = Path.Combine(dataPath, "Managed");

        return new GameInstallation
        {
            RootPath = root,
            ExecutablePath = executablePath,
            DataPath = dataPath,
            ManagedPath = managedPath,
            Runtime = DetectRuntime(root, managedPath),
        };
    }

    private static string? FindExecutable(string root)
    {
        if (OperatingSystem.IsWindows())
        {
            var windowsExecutable = Path.Combine(root, $"{GameExecutableName}.exe");
            return File.Exists(windowsExecutable) ? windowsExecutable : null;
        }

        if (OperatingSystem.IsMacOS())
        {
            var macExecutable = Path.Combine(
                root,
                $"{GameExecutableName}.app",
                "Contents",
                "MacOS",
                GameExecutableName);

            if (File.Exists(macExecutable))
                return macExecutable;
        }

        var linuxExecutable = Path.Combine(root, $"{GameExecutableName}.x86_64");

        if (File.Exists(linuxExecutable))
            return linuxExecutable;

        var plainExecutable = Path.Combine(root, GameExecutableName);
        return File.Exists(plainExecutable) ? plainExecutable : null;
    }

    private static GameRuntime DetectRuntime(string root, string managedPath)
    {
        if (File.Exists(Path.Combine(managedPath, "Assembly-CSharp.dll")))
            return GameRuntime.Mono;

        if (File.Exists(Path.Combine(root, "GameAssembly.dll")))
            return GameRuntime.Il2Cpp;

        return GameRuntime.Unknown;
    }

    private static List<string> GetSteamRoots()
    {
        var roots = new List<string>();

        if (OperatingSystem.IsWindows())
        {
            AddIfExists(roots, Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),
                "Steam"));
            AddIfExists(roots, Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
                "Steam"));
        }
        else if (OperatingSystem.IsLinux())
        {
            var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            AddIfExists(roots, Path.Combine(home, ".steam", "steam"));
            AddIfExists(roots, Path.Combine(home, ".local", "share", "Steam"));

            var xdgDataHome = Environment.GetEnvironmentVariable("XDG_DATA_HOME");
            if (!string.IsNullOrWhiteSpace(xdgDataHome))
                AddIfExists(roots, Path.Combine(xdgDataHome, "Steam"));

            AddIfExists(roots, Path.Combine(
                home,
                ".var",
                "app",
                "com.valvesoftware.Steam",
                ".local",
                "share",
                "Steam"));
        }
        else if (OperatingSystem.IsMacOS())
        {
            var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            AddIfExists(roots, Path.Combine(home, "Library", "Application Support", "Steam"));
        }

        return roots;
    }

    private static void AddIfExists(List<string> roots, string path)
    {
        if (Directory.Exists(path) && !ContainsPath(roots, path))
            roots.Add(path);
    }

    private static bool ContainsPath(List<string> paths, string path)
    {
        for (var i = 0; i < paths.Count; i++)
        {
            if (string.Equals(paths[i], path, StringComparison.OrdinalIgnoreCase))
                return true;
        }

        return false;
    }
}
