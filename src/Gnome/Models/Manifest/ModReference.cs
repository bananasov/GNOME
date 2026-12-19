namespace Gnome.Models.Manifest;

/// <summary>
/// Identifies a mod and a version.
/// </summary>
public sealed record ModReference
{
    /// <summary>
    /// Gets or sets the mod identifier.
    /// </summary>
    /// <value>The unique identifier of the mod.</value>
    public required string Id { get; init; }

    /// <summary>
    /// Gets or sets the mod version.
    /// </summary>
    /// <value>The version string of the mod.</value>
    public required string Version { get; init; }
}
