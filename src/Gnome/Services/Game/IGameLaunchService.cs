using Gnome.Models.Game;
using Gnome.Models.Profiles;

namespace Gnome.Services.Game;

/// <summary>
/// Launches the game with a profile.
/// </summary>
public interface IGameLaunchService
{
    /// <summary>
    /// Launches the game using the profile's BepInEx installation.
    /// </summary>
    /// <param name="game">The game installation.</param>
    /// <param name="profile">The profile to launch.</param>
    /// <param name="cancellationToken">The token to cancel the operation.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task LaunchAsync(GameInstallation game, GameProfile profile, CancellationToken cancellationToken = default);
}
