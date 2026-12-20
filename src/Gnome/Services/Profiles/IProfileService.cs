using Gnome.Models.Profiles;

namespace Gnome.Services.Profiles;

/// <summary>
/// Manages game profiles.
/// </summary>
public interface IProfileService
{
    /// <summary>
    /// Gets all profiles.
    /// </summary>
    /// <param name="cancellationToken">The token to cancel the operation.</param>
    /// <returns>The profiles.</returns>
    Task<IReadOnlyList<GameProfile>> GetProfilesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a profile by identifier.
    /// </summary>
    /// <param name="id">The profile identifier.</param>
    /// <param name="cancellationToken">The token to cancel the operation.</param>
    /// <returns>The profile, or <see langword="null" /> if it was not found.</returns>
    Task<GameProfile?> GetAsync(string id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates a profile.
    /// </summary>
    /// <param name="name">The profile name.</param>
    /// <param name="cancellationToken">The token to cancel the operation.</param>
    /// <returns>The created profile.</returns>
    Task<GameProfile> CreateAsync(string name, CancellationToken cancellationToken = default);

    /// <summary>
    /// Renames a profile.
    /// </summary>
    /// <param name="id">The profile identifier.</param>
    /// <param name="name">The new profile name.</param>
    /// <param name="cancellationToken">The token to cancel the operation.</param>
    /// <returns>The updated profile.</returns>
    Task<GameProfile> RenameAsync(string id, string name, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes a profile.
    /// </summary>
    /// <param name="id">The profile identifier.</param>
    /// <param name="cancellationToken">The token to cancel the operation.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task DeleteAsync(string id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Saves a profile.
    /// </summary>
    /// <param name="profile">The profile to save.</param>
    /// <param name="cancellationToken">The token to cancel the operation.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task SaveAsync(GameProfile profile, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the active profile.
    /// </summary>
    /// <param name="cancellationToken">The token to cancel the operation.</param>
    /// <returns>The active profile, or <see langword="null" /> if no profile is active.</returns>
    Task<GameProfile?> GetActiveAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Sets the active profile.
    /// </summary>
    /// <param name="id">The profile identifier.</param>
    /// <param name="cancellationToken">The token to cancel the operation.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task SetActiveAsync(string id, CancellationToken cancellationToken = default);
}
