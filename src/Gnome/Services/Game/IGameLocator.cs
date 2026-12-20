using Gnome.Models.Game;

namespace Gnome.Services.Game;

/// <summary>
/// Locates and inspects Nuclear Option installations.
/// </summary>
public interface IGameLocator
{
    /// <summary>
    /// Locates the game through Steam.
    /// </summary>
    /// <param name="cancellationToken">The token to cancel the operation.</param>
    /// <returns>The detected game installation, or <see langword="null" /> if it was not found.</returns>
    Task<GameInstallation?> LocateAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Inspects a game path.
    /// </summary>
    /// <param name="path">The game root directory or executable path.</param>
    /// <param name="cancellationToken">The token to cancel the operation.</param>
    /// <returns>The inspected game installation, or <see langword="null" /> if the path is not a valid game installation.</returns>
    Task<GameInstallation?> InspectAsync(string path, CancellationToken cancellationToken = default);
}
