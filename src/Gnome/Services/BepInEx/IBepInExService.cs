using Gnome.Models.BepInEx;
using Gnome.Models.Game;

namespace Gnome.Services.BepInEx;

/// <summary>
/// Installs and manages BepInEx runtimes in profiles.
/// </summary>
public interface IBepInExService
{
    /// <summary>
    /// Installs BepInEx into a profile.
    /// </summary>
    /// <param name="game">The game installation.</param>
    /// <param name="profileRoot">The profile root directory.</param>
    /// <param name="platform">The target platform.</param>
    /// <param name="cancellationToken">The token to cancel the operation.</param>
    /// <returns>The installed BepInEx runtime.</returns>
    Task<BepInExInstallation> InstallAsync(
        GameInstallation game,
        string profileRoot,
        BepInExPlatform platform,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the BepInEx installation in a profile.
    /// </summary>
    /// <param name="profileRoot">The profile root directory.</param>
    /// <param name="cancellationToken">The token to cancel the operation.</param>
    /// <returns>The installed BepInEx runtime, or <see langword="null" /> if BepInEx is not installed.</returns>
    Task<BepInExInstallation?> GetAsync(string profileRoot, CancellationToken cancellationToken = default);

    /// <summary>
    /// Removes BepInEx from a profile.
    /// </summary>
    /// <param name="profileRoot">The profile root directory.</param>
    /// <param name="cancellationToken">The token to cancel the operation.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task RemoveAsync(string profileRoot, CancellationToken cancellationToken = default);
}
