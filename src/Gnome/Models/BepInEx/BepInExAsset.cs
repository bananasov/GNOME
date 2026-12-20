namespace Gnome.Models.BepInEx;

/// <summary>
/// Represents a downloadable BepInEx release asset.
/// </summary>
public sealed record BepInExAsset
{
    /// <summary>
    /// Gets the target platform.
    /// </summary>
    /// <value>The platform that the asset targets.</value>
    public required BepInExPlatform Platform { get; init; }

    /// <summary>
    /// Gets the file name.
    /// </summary>
    /// <value>The name of the release asset file.</value>
    public required string FileName { get; init; }

    /// <summary>
    /// Gets the download URL.
    /// </summary>
    /// <value>The URI used to download the asset.</value>
    public required Uri DownloadUrl { get; init; }

    /// <summary>
    /// Gets the SHA-256 hash.
    /// </summary>
    /// <value>The lowercase hexadecimal SHA-256 hash of the asset.</value>
    public required string Sha256 { get; init; }
}
