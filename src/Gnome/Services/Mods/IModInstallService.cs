using Gnome.Models.Manifest;
using Gnome.Models.Profiles;

namespace Gnome.Services.Mods;

/// <summary>
/// Installs and manages mods in profiles.
/// </summary>
public interface IModInstallService
{
    /// <summary>
    /// Installs a mod artifact into a profile.
    /// </summary>
    /// <param name="profile">The target profile.</param>
    /// <param name="manifest">The mod manifest.</param>
    /// <param name="artifact">The artifact to install.</param>
    /// <param name="cancellationToken">The token to cancel the operation.</param>
    /// <returns>The installed mod.</returns>
    Task<ProfileMod> InstallAsync(
        GameProfile profile,
        ModManifest manifest,
        ModArtifact artifact,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Uninstalls a mod from a profile.
    /// </summary>
    /// <param name="profile">The target profile.</param>
    /// <param name="modId">The mod identifier.</param>
    /// <param name="cancellationToken">The token to cancel the operation.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task UninstallAsync(GameProfile profile, string modId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Enables or disables a mod in a profile.
    /// </summary>
    /// <param name="profile">The target profile.</param>
    /// <param name="modId">The mod identifier.</param>
    /// <param name="enabled">Whether the mod should be enabled.</param>
    /// <param name="cancellationToken">The token to cancel the operation.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task SetEnabledAsync(
        GameProfile profile,
        string modId,
        bool enabled,
        CancellationToken cancellationToken = default);
}
