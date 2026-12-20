using Gnome.Models.Manifest;
using Gnome.Models.Mods;

namespace Gnome.Services.Mods;

/// <summary>
/// Resolves mod dependencies into an install plan.
/// </summary>
public interface IModDependencyResolver
{
    /// <summary>
    /// Resolves the install plan for a mod artifact.
    /// </summary>
    /// <param name="manifest">The mod manifest.</param>
    /// <param name="artifact">The selected artifact.</param>
    /// <param name="allManifests">All available manifests.</param>
    /// <param name="cancellationToken">The token to cancel the operation.</param>
    /// <returns>The install plan.</returns>
    Task<IReadOnlyList<ModInstallItem>> ResolveAsync(
        ModManifest manifest,
        ModArtifact artifact,
        IReadOnlyList<ModManifest> allManifests,
        CancellationToken cancellationToken = default);
}
