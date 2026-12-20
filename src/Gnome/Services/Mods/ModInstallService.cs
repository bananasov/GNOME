using System.IO.Compression;
using System.Security.Cryptography;
using Gnome.Models.Manifest;
using Gnome.Models.Profiles;
using Gnome.Services.Profiles;
using Gnome.Services.Storage;

namespace Gnome.Services.Mods;

/// <summary>
/// Installs and manages mods in profiles.
/// </summary>
/// <param name="profileService">The profile service, or <see langword="null" /> to create one.</param>
/// <param name="httpClient">The HTTP client to use, or <see langword="null" /> to create one.</param>
public sealed class ModInstallService(
    IProfileService? profileService = null,
    HttpClient? httpClient = null) : IModInstallService, IDisposable
{
    private readonly IProfileService profileService = profileService ?? new ProfileService();
    private readonly HttpClient httpClient = httpClient ?? new HttpClient();
    private readonly bool ownsClient = httpClient is null;

    /// <inheritdoc />
    public async Task<ProfileMod> InstallAsync(
        GameProfile profile,
        ModManifest manifest,
        ModArtifact artifact,
        CancellationToken cancellationToken = default)
    {
        var cacheDirectory = GnomePaths.GetModCacheDirectory(manifest.Id, artifact.Version);
        Directory.CreateDirectory(cacheDirectory);

        var archivePath = Path.Combine(cacheDirectory, artifact.FileName);

        if (!File.Exists(archivePath))
            await DownloadAsync(artifact.DownloadUrl, archivePath, cancellationToken);

        var expectedHash = GetExpectedSha256(artifact.Hash);

        if (expectedHash is not null)
            await VerifyHashAsync(archivePath, expectedHash, cancellationToken);

        var pluginsDirectory = GnomePaths.GetPluginsPath(profile.Id);
        var disabledPluginsDirectory = GnomePaths.GetDisabledPluginsPath(profile.Id);
        var modDirectory = Path.Combine(pluginsDirectory, manifest.Id);
        var disabledModDirectory = Path.Combine(disabledPluginsDirectory, manifest.Id);

        if (Directory.Exists(modDirectory))
            Directory.Delete(modDirectory, recursive: true);

        if (Directory.Exists(disabledModDirectory))
            Directory.Delete(disabledModDirectory, recursive: true);

        Directory.CreateDirectory(modDirectory);

        if (artifact.FileName.EndsWith(".zip", StringComparison.OrdinalIgnoreCase))
            ZipFile.ExtractToDirectory(archivePath, modDirectory, overwriteFiles: true);
        else
            File.Copy(archivePath, Path.Combine(modDirectory, artifact.FileName), overwrite: true);

        var profileMod = new ProfileMod
        {
            ModId = manifest.Id,
            DisplayName = manifest.DisplayName,
            Version = artifact.Version,
            Enabled = true,
        };

        var mods = new List<ProfileMod>(profile.Mods.Count + 1);

        for (var i = 0; i < profile.Mods.Count; i++)
        {
            if (!string.Equals(profile.Mods[i].ModId, manifest.Id, StringComparison.Ordinal))
                mods.Add(profile.Mods[i]);
        }

        mods.Add(profileMod);
        await profileService.SaveAsync(profile with { Mods = mods }, cancellationToken);

        return profileMod;
    }

    /// <inheritdoc />
    public async Task UninstallAsync(
        GameProfile profile,
        string modId,
        CancellationToken cancellationToken = default)
    {
        DeleteModDirectory(GnomePaths.GetPluginsPath(profile.Id), modId);
        DeleteModDirectory(GnomePaths.GetDisabledPluginsPath(profile.Id), modId);

        var mods = new List<ProfileMod>(profile.Mods.Count);

        for (var i = 0; i < profile.Mods.Count; i++)
        {
            if (!string.Equals(profile.Mods[i].ModId, modId, StringComparison.Ordinal))
                mods.Add(profile.Mods[i]);
        }

        await profileService.SaveAsync(profile with { Mods = mods }, cancellationToken);
    }

    /// <inheritdoc />
    public async Task SetEnabledAsync(
        GameProfile profile,
        string modId,
        bool enabled,
        CancellationToken cancellationToken = default)
    {
        var mods = new List<ProfileMod>(profile.Mods.Count);
        var found = false;

        for (var i = 0; i < profile.Mods.Count; i++)
        {
            var mod = profile.Mods[i];

            if (string.Equals(mod.ModId, modId, StringComparison.Ordinal))
            {
                found = true;
                mods.Add(mod with { Enabled = enabled });
            }
            else
            {
                mods.Add(mod);
            }
        }

        if (!found)
            throw new InvalidOperationException($"Mod '{modId}' is not installed in profile '{profile.Id}'.");

        var pluginsDirectory = GnomePaths.GetPluginsPath(profile.Id);
        var disabledPluginsDirectory = GnomePaths.GetDisabledPluginsPath(profile.Id);
        var sourceDirectory = Path.Combine(enabled ? disabledPluginsDirectory : pluginsDirectory, modId);
        var destinationDirectory = Path.Combine(enabled ? pluginsDirectory : disabledPluginsDirectory, modId);

        if (Directory.Exists(sourceDirectory) && !Directory.Exists(destinationDirectory))
        {
            Directory.CreateDirectory(Path.GetDirectoryName(destinationDirectory)!);
            Directory.Move(sourceDirectory, destinationDirectory);
        }

        await profileService.SaveAsync(profile with { Mods = mods }, cancellationToken);
    }

    /// <summary>
    /// Releases the HTTP client when this service owns it.
    /// </summary>
    public void Dispose()
    {
        if (ownsClient)
            httpClient.Dispose();
    }

    private async Task DownloadAsync(Uri url, string destinationPath, CancellationToken cancellationToken)
    {
        var temporaryPath = destinationPath + ".part";

        try
        {
            await using var source = await httpClient.GetStreamAsync(url, cancellationToken);
            await using var destination = File.Create(temporaryPath);
            await source.CopyToAsync(destination, cancellationToken);
        }
        catch
        {
            if (File.Exists(temporaryPath))
                File.Delete(temporaryPath);

            throw;
        }

        File.Move(temporaryPath, destinationPath, overwrite: true);
    }

    private static async Task VerifyHashAsync(
        string path,
        string expectedSha256,
        CancellationToken cancellationToken)
    {
        await using var stream = File.OpenRead(path);
        var hash = await SHA256.HashDataAsync(stream, cancellationToken);
        var actual = Convert.ToHexString(hash).ToLowerInvariant();

        if (string.Equals(actual, expectedSha256, StringComparison.OrdinalIgnoreCase))
            return;

        File.Delete(path);
        throw new InvalidDataException(
            $"Mod archive hash mismatch. Expected {expectedSha256}, got {actual}.");
    }

    private static string? GetExpectedSha256(string? hash)
    {
        if (string.IsNullOrWhiteSpace(hash))
            return null;

        const string prefix = "sha256:";
        return hash.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)
            ? hash[prefix.Length..]
            : hash;
    }

    private static void DeleteModDirectory(string pluginsDirectory, string modId)
    {
        var directory = Path.Combine(pluginsDirectory, modId);

        if (Directory.Exists(directory))
            Directory.Delete(directory, recursive: true);
    }
}
