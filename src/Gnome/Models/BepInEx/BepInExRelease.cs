namespace Gnome.Models.BepInEx;

/// <summary>
/// Represents a BepInEx release.
/// </summary>
public sealed record BepInExRelease
{
    /// <summary>
    /// Gets the release version.
    /// </summary>
    /// <value>The version string of the release.</value>
    public required string Version { get; init; }

    /// <summary>
    /// Gets the release assets.
    /// </summary>
    /// <value>The downloadable assets for the release.</value>
    public required IReadOnlyList<BepInExAsset> Assets { get; init; }
}
