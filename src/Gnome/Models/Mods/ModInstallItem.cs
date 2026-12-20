using Gnome.Models.Manifest;

namespace Gnome.Models.Mods;

/// <summary>
/// Pairs a mod manifest with the artifact to install.
/// </summary>
public sealed record ModInstallItem
{
    /// <summary>
    /// Gets the mod manifest.
    /// </summary>
    /// <value>The manifest that describes the mod.</value>
    public required ModManifest Manifest { get; init; }

    /// <summary>
    /// Gets the artifact to install.
    /// </summary>
    /// <value>The artifact selected for installation.</value>
    public required ModArtifact Artifact { get; init; }
}
