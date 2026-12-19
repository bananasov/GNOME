namespace Gnome.Models.Manifest;

/// <summary>
/// Represents a downloadable file for a mod.
/// </summary>
public sealed record ModArtifact
{
    /// <summary>
    /// Gets or sets the file name.
    /// </summary>
    /// <value>The name of the artifact file.</value>
    public required string FileName { get; init; }

    /// <summary>
    /// Gets or sets the artifact version.
    /// </summary>
    /// <value>The version string of the artifact.</value>
    public required string Version { get; init; }

    /// <summary>
    /// Gets or sets the artifact category.
    /// </summary>
    /// <value>The category of the artifact.</value>
    public required string Category { get; init; }

    /// <summary>
    /// Gets or sets the artifact type.
    /// </summary>
    /// <value>The type of the artifact.</value>
    public required string Type { get; init; }

    /// <summary>
    /// Gets or sets the game version.
    /// </summary>
    /// <value>The game version that the artifact targets, or <see langword="null" /> if the manifest does not specify a version.</value>
    public string? GameVersion { get; init; }

    /// <summary>
    /// Gets or sets the download URL.
    /// </summary>
    /// <value>The URI used to download the artifact.</value>
    public required Uri DownloadUrl { get; init; }

    /// <summary>
    /// Gets or sets the artifact hash.
    /// </summary>
    /// <value>The hash of the artifact file, or <see langword="null" /> if the manifest does not specify a hash.</value>
    public string? Hash { get; init; }

    /// <summary>
    /// Gets or sets the mod that this artifact extends.
    /// </summary>
    /// <value>The extended mod reference, or <see langword="null" /> if the artifact does not extend a mod.</value>
    public ModReference? Extends { get; init; }

    /// <summary>
    /// Gets or sets the dependencies of the artifact.
    /// </summary>
    /// <value>The list of required mod references. The default is an empty list.</value>
    public IReadOnlyList<ModReference> Dependencies { get; init; } = [];

    /// <summary>
    /// Gets or sets the incompatibilities of the artifact.
    /// </summary>
    /// <value>The list of incompatible mod references. The default is an empty list.</value>
    public IReadOnlyList<ModReference> Incompatibilities { get; init; } = [];
}
