using Gnome.Models.BepInEx;
using Gnome.Models.Game;

namespace Gnome.Services.BepInEx;

/// <summary>
/// Detects and installs the Doorstop proxy in the game directory.
/// </summary>
public sealed class DoorstopService : IDoorstopService
{
    private const string ProxyFileName = "winhttp.dll";
    private const string ConfigFileName = "doorstop_config.ini";
    private const string VersionFileName = ".doorstop_version";

    private const string DefaultConfig = """
        [General]
        enabled=false
        target_assembly=BepInEx\core\BepInEx.Preloader.dll

        [UnityMono]
        dll_search_path_override=
        debug_enabled=false
        debug_address=127.0.0.1:10000
        debug_suspend=false
        """;

    /// <inheritdoc />
    public async Task<DoorstopInstallation?> GetAsync(
        GameInstallation game,
        CancellationToken cancellationToken = default)
    {
        var proxyPath = Path.Combine(game.RootPath, ProxyFileName);

        if (!File.Exists(proxyPath))
            return null;

        var configPath = Path.Combine(game.RootPath, ConfigFileName);
        var versionPath = Path.Combine(game.RootPath, VersionFileName);
        var version = File.Exists(versionPath)
            ? (await File.ReadAllTextAsync(versionPath, cancellationToken)).Trim()
            : null;

        return new DoorstopInstallation
        {
            Version = version,
            ProxyPath = proxyPath,
            ConfigPath = configPath,
            SupportsCliOverrides = SupportsCliOverrides(version),
        };
    }

    /// <inheritdoc />
    public async Task<DoorstopInstallation> EnsureAsync(
        GameInstallation game,
        string sourceDirectory,
        CancellationToken cancellationToken = default)
    {
        var proxyPath = Path.Combine(game.RootPath, ProxyFileName);

        if (!File.Exists(proxyPath))
        {
            var sourceProxyPath = Path.Combine(sourceDirectory, ProxyFileName);

            if (!File.Exists(sourceProxyPath))
                throw new FileNotFoundException("The Doorstop proxy was not found in the BepInEx archive.", sourceProxyPath);

            File.Copy(sourceProxyPath, proxyPath, overwrite: false);
        }

        var configPath = Path.Combine(game.RootPath, ConfigFileName);

        if (!File.Exists(configPath))
            await File.WriteAllTextAsync(configPath, DefaultConfig, cancellationToken);

        var versionPath = Path.Combine(game.RootPath, VersionFileName);

        if (!File.Exists(versionPath))
        {
            var sourceVersionPath = Path.Combine(sourceDirectory, VersionFileName);

            if (File.Exists(sourceVersionPath))
                File.Copy(sourceVersionPath, versionPath, overwrite: false);
        }

        return await GetAsync(game, cancellationToken)
            ?? throw new InvalidOperationException("The Doorstop proxy could not be installed.");
    }

    private static bool SupportsCliOverrides(string? version)
    {
        if (string.IsNullOrWhiteSpace(version))
            return false;

        var dot = version.IndexOf('.');
        var majorText = dot >= 0 ? version[..dot] : version;
        return int.TryParse(majorText, out var major) && major >= 4;
    }
}
