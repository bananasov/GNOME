namespace Gnome.Models.BepInEx;

/// <summary>
/// Represents a BepInEx installation inside a profile.
/// </summary>
public sealed record BepInExInstallation
{
    /// <summary>
    /// Gets the installed BepInEx version.
    /// </summary>
    /// <value>The version string of the installed BepInEx runtime.</value>
    public required string Version { get; init; }

    /// <summary>
    /// Gets the BepInEx root directory.
    /// </summary>
    /// <value>The directory that contains the BepInEx runtime.</value>
    public required string RootPath { get; init; }

    /// <summary>
    /// Gets the preloader assembly path.
    /// </summary>
    /// <value>The full path to <c>BepInEx.Preloader.dll</c>.</value>
    public required string PreloaderPath { get; init; }
}
