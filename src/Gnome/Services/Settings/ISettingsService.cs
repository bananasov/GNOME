using Gnome.Models.Settings;

namespace Gnome.Services.Settings;

/// <summary>
/// Provides persisted application settings.
/// </summary>
public interface ISettingsService
{
    /// <summary>
    /// Gets the application settings.
    /// </summary>
    /// <param name="cancellationToken">The token to cancel the operation.</param>
    /// <returns>The application settings.</returns>
    Task<AppSettings> GetAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Saves the application settings.
    /// </summary>
    /// <param name="settings">The settings to save.</param>
    /// <param name="cancellationToken">The token to cancel the operation.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task SaveAsync(AppSettings settings, CancellationToken cancellationToken = default);
}
