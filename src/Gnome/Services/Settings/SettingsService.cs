using System.Text.Json;
using Gnome.Models.Settings;
using Gnome.Services.Storage;

namespace Gnome.Services.Settings;

/// <summary>
/// Loads and saves application settings.
/// </summary>
public sealed class SettingsService : ISettingsService
{
    /// <inheritdoc />
    public async Task<AppSettings> GetAsync(CancellationToken cancellationToken = default)
    {
        if (!File.Exists(GnomePaths.SettingsPath))
            return new AppSettings();

        await using var stream = File.OpenRead(GnomePaths.SettingsPath);
        return await JsonSerializer.DeserializeAsync(
            stream,
            GnomeJsonContext.Default.AppSettings,
            cancellationToken) ?? new AppSettings();
    }

    /// <inheritdoc />
    public async Task SaveAsync(AppSettings settings, CancellationToken cancellationToken = default)
    {
        Directory.CreateDirectory(GnomePaths.Root);

        await using var stream = File.Create(GnomePaths.SettingsPath);
        await JsonSerializer.SerializeAsync(
            stream,
            settings,
            GnomeJsonContext.Default.AppSettings,
            cancellationToken);
    }
}
