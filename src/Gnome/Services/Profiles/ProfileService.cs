using System.Text.Json;
using Gnome.Models.Profiles;
using Gnome.Services.Settings;
using Gnome.Services.Storage;

namespace Gnome.Services.Profiles;

/// <summary>
/// Manages game profiles.
/// </summary>
/// <param name="settingsService">The settings service, or <see langword="null" /> to create one.</param>
public sealed class ProfileService(ISettingsService? settingsService = null) : IProfileService
{
    private readonly ISettingsService settingsService = settingsService ?? new SettingsService();

    /// <inheritdoc />
    public async Task<IReadOnlyList<GameProfile>> GetProfilesAsync(CancellationToken cancellationToken = default)
    {
        if (!Directory.Exists(GnomePaths.ProfilesRoot))
            return [];

        var profiles = new List<GameProfile>();
        var directories = Directory.GetDirectories(GnomePaths.ProfilesRoot);

        for (var i = 0; i < directories.Length; i++)
        {
            var profile = await ReadProfileAsync(
                Path.Combine(directories[i], "profile.json"),
                cancellationToken);

            if (profile is not null)
                profiles.Add(profile);
        }

        profiles.Sort(static (left, right) =>
            string.Compare(left.Name, right.Name, StringComparison.OrdinalIgnoreCase));

        return profiles;
    }

    /// <inheritdoc />
    public Task<GameProfile?> GetAsync(string id, CancellationToken cancellationToken = default) =>
        ReadProfileAsync(GnomePaths.GetProfileFile(id), cancellationToken);

    /// <inheritdoc />
    public async Task<GameProfile> CreateAsync(string name, CancellationToken cancellationToken = default)
    {
        var profile = new GameProfile
        {
            Id = Guid.NewGuid().ToString("N"),
            Name = name,
        };

        await SaveAsync(profile, cancellationToken);

        var settings = await settingsService.GetAsync(cancellationToken);

        if (string.IsNullOrWhiteSpace(settings.ActiveProfileId))
            await settingsService.SaveAsync(settings with { ActiveProfileId = profile.Id }, cancellationToken);

        return profile;
    }

    /// <inheritdoc />
    public async Task<GameProfile> RenameAsync(
        string id,
        string name,
        CancellationToken cancellationToken = default)
    {
        var profile = await GetAsync(id, cancellationToken)
            ?? throw new InvalidOperationException($"Profile '{id}' was not found.");
        var updated = profile with { Name = name };
        await SaveAsync(updated, cancellationToken);
        return updated;
    }

    /// <inheritdoc />
    public async Task DeleteAsync(string id, CancellationToken cancellationToken = default)
    {
        var directory = GnomePaths.GetProfileDirectory(id);

        if (Directory.Exists(directory))
            Directory.Delete(directory, recursive: true);

        var settings = await settingsService.GetAsync(cancellationToken);

        if (string.Equals(settings.ActiveProfileId, id, StringComparison.Ordinal))
            await settingsService.SaveAsync(settings with { ActiveProfileId = null }, cancellationToken);
    }

    /// <inheritdoc />
    public async Task SaveAsync(GameProfile profile, CancellationToken cancellationToken = default)
    {
        Directory.CreateDirectory(GnomePaths.GetProfileDirectory(profile.Id));

        await using var stream = File.Create(GnomePaths.GetProfileFile(profile.Id));
        await JsonSerializer.SerializeAsync(
            stream,
            profile,
            GnomeJsonContext.Default.GameProfile,
            cancellationToken);
    }

    /// <inheritdoc />
    public async Task<GameProfile?> GetActiveAsync(CancellationToken cancellationToken = default)
    {
        var settings = await settingsService.GetAsync(cancellationToken);

        if (string.IsNullOrWhiteSpace(settings.ActiveProfileId))
            return null;

        return await GetAsync(settings.ActiveProfileId, cancellationToken);
    }

    /// <inheritdoc />
    public async Task SetActiveAsync(string id, CancellationToken cancellationToken = default)
    {
        var settings = await settingsService.GetAsync(cancellationToken);
        await settingsService.SaveAsync(settings with { ActiveProfileId = id }, cancellationToken);
    }

    private static async Task<GameProfile?> ReadProfileAsync(
        string path,
        CancellationToken cancellationToken)
    {
        if (!File.Exists(path))
            return null;

        await using var stream = File.OpenRead(path);
        return await JsonSerializer.DeserializeAsync(
            stream,
            GnomeJsonContext.Default.GameProfile,
            cancellationToken);
    }
}
