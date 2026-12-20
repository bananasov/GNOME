using Gnome.Models.Manifest;
using Gnome.Models.Mods;

namespace Gnome.Services.Mods;

/// <summary>
/// Resolves mod dependencies into an install plan.
/// </summary>
public sealed class ModDependencyResolver : IModDependencyResolver
{
    /// <inheritdoc />
    public Task<IReadOnlyList<ModInstallItem>> ResolveAsync(
        ModManifest manifest,
        ModArtifact artifact,
        IReadOnlyList<ModManifest> allManifests,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        // TODO: Resolve dependencies, incompatibilities, and extends.
        IReadOnlyList<ModInstallItem> items =
        [
            new ModInstallItem
            {
                Manifest = manifest,
                Artifact = artifact,
            },
        ];

        return Task.FromResult(items);
    }
}
