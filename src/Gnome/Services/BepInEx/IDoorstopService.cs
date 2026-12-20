using Gnome.Models.BepInEx;
using Gnome.Models.Game;

namespace Gnome.Services.BepInEx;

/// <summary>
/// Detects and installs the Doorstop proxy in the game directory.
/// </summary>
public interface IDoorstopService
{
    /// <summary>
    /// Gets the Doorstop installation in the game directory.
    /// </summary>
    /// <param name="game">The game installation.</param>
    /// <param name="cancellationToken">The token to cancel the operation.</param>
    /// <returns>The Doorstop installation, or <see langword="null" /> if the proxy is not installed.</returns>
    Task<DoorstopInstallation?> GetAsync(GameInstallation game, CancellationToken cancellationToken = default);

    /// <summary>
    /// Ensures the Doorstop proxy is installed in the game directory.
    /// </summary>
    /// <param name="game">The game installation.</param>
    /// <param name="sourceDirectory">The directory that contains the extracted BepInEx proxy files.</param>
    /// <param name="cancellationToken">The token to cancel the operation.</param>
    /// <returns>The Doorstop installation.</returns>
    Task<DoorstopInstallation> EnsureAsync(
        GameInstallation game,
        string sourceDirectory,
        CancellationToken cancellationToken = default);
}
