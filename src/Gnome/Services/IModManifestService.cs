using Gnome.Models.Manifest;

namespace Gnome.Services;

/// <summary>
/// Provides mod manifests from the NOMNOM manifest source.
/// </summary>
public interface IModManifestService
{
    /// <summary>
    /// Gets all mod manifests.
    /// </summary>
    /// <param name="cancellationToken">The token to cancel the operation.</param>
    /// <returns>The list of mod manifests.</returns>
    Task<IReadOnlyList<ModManifest>> GetManifestsAsync(CancellationToken cancellationToken = default);
}
