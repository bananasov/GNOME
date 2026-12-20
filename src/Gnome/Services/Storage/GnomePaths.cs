namespace Gnome.Services.Storage;

/// <summary>
/// Provides application data paths.
/// </summary>
public static class GnomePaths
{
    private const string AppFolderName = "Gnome";

    /// <summary>
    /// Gets the application data root directory.
    /// </summary>
    /// <value>The root directory for GNOME data.</value>
    public static string Root { get; } = ResolveRoot();

    /// <summary>
    /// Gets the profiles directory.
    /// </summary>
    /// <value>The directory that contains all profiles.</value>
    public static string ProfilesRoot => Path.Combine(Root, "profiles");

    /// <summary>
    /// Gets the cache directory.
    /// </summary>
    /// <value>The directory that contains downloaded artifacts.</value>
    public static string CacheRoot => Path.Combine(Root, "cache");

    /// <summary>
    /// Gets the settings file path.
    /// </summary>
    /// <value>The full path to <c>settings.json</c>.</value>
    public static string SettingsPath => Path.Combine(Root, "settings.json");

    /// <summary>
    /// Gets a profile directory.
    /// </summary>
    /// <param name="profileId">The profile identifier.</param>
    /// <returns>The profile directory path.</returns>
    public static string GetProfileDirectory(string profileId) =>
        Path.Combine(ProfilesRoot, profileId);

    /// <summary>
    /// Gets a profile metadata file.
    /// </summary>
    /// <param name="profileId">The profile identifier.</param>
    /// <returns>The full path to <c>profile.json</c>.</returns>
    public static string GetProfileFile(string profileId) =>
        Path.Combine(GetProfileDirectory(profileId), "profile.json");

    /// <summary>
    /// Gets a profile's BepInEx root directory.
    /// </summary>
    /// <param name="profileId">The profile identifier.</param>
    /// <returns>The BepInEx root directory path.</returns>
    public static string GetBepInExRoot(string profileId) =>
        Path.Combine(GetProfileDirectory(profileId), "BepInEx");

    /// <summary>
    /// Gets a profile's enabled plugins directory.
    /// </summary>
    /// <param name="profileId">The profile identifier.</param>
    /// <returns>The enabled plugins directory path.</returns>
    public static string GetPluginsPath(string profileId) =>
        Path.Combine(GetBepInExRoot(profileId), "plugins");

    /// <summary>
    /// Gets a profile's disabled plugins directory.
    /// </summary>
    /// <param name="profileId">The profile identifier.</param>
    /// <returns>The disabled plugins directory path.</returns>
    public static string GetDisabledPluginsPath(string profileId) =>
        Path.Combine(GetBepInExRoot(profileId), "plugins-disabled");

    /// <summary>
    /// Gets a BepInEx cache directory.
    /// </summary>
    /// <param name="version">The BepInEx version.</param>
    /// <returns>The cache directory path for the version.</returns>
    public static string GetBepInExCacheDirectory(string version) =>
        Path.Combine(CacheRoot, "bepinex", version);

    /// <summary>
    /// Gets a mod cache directory.
    /// </summary>
    /// <param name="modId">The mod identifier.</param>
    /// <param name="version">The mod version.</param>
    /// <returns>The cache directory path for the mod version.</returns>
    public static string GetModCacheDirectory(string modId, string version) =>
        Path.Combine(CacheRoot, "mods", modId, version);

    private static string ResolveRoot()
    {
        if (OperatingSystem.IsLinux())
        {
            var xdgDataHome = Environment.GetEnvironmentVariable("XDG_DATA_HOME");
            if (!string.IsNullOrWhiteSpace(xdgDataHome))
                return Path.Combine(xdgDataHome, AppFolderName);
        }

        var appData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        return Path.Combine(appData, AppFolderName);
    }
}
