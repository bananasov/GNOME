using System.IO.Compression;
using System.Security.Cryptography;
using Gnome.Models.BepInEx;
using Gnome.Models.Game;
using Gnome.Services.Storage;

namespace Gnome.Services.BepInEx;

/// <summary>
/// Installs and manages BepInEx runtimes in profiles.
/// </summary>
/// <param name="httpClient">The HTTP client to use, or <see langword="null" /> to create one.</param>
/// <param name="doorstopService">The Doorstop service, or <see langword="null" /> to create one.</param>
public sealed class BepInExService(
    HttpClient? httpClient = null,
    IDoorstopService? doorstopService = null) : IBepInExService, IDisposable
{
    private readonly HttpClient httpClient = httpClient ?? new HttpClient();
    private readonly bool ownsClient = httpClient is null;
    private readonly IDoorstopService doorstopService = doorstopService ?? new DoorstopService();

    /// <inheritdoc />
    public async Task<BepInExInstallation> InstallAsync(
        GameInstallation game,
        string profileRoot,
        BepInExPlatform platform,
        CancellationToken cancellationToken = default)
    {
        var asset = BepInExCatalog.GetAsset(platform);
        var cacheDirectory = GnomePaths.GetBepInExCacheDirectory(BepInExCatalog.Current.Version);
        Directory.CreateDirectory(cacheDirectory);

        var archivePath = Path.Combine(cacheDirectory, asset.FileName);

        if (!File.Exists(archivePath))
            await DownloadAsync(asset.DownloadUrl, archivePath, cancellationToken);

        await VerifyHashAsync(archivePath, asset.Sha256, cancellationToken);

        var stagingDirectory = Path.Combine(cacheDirectory, "staging");

        if (Directory.Exists(stagingDirectory))
            Directory.Delete(stagingDirectory, recursive: true);

        ZipFile.ExtractToDirectory(archivePath, stagingDirectory, overwriteFiles: true);

        var sourceBepInEx = Path.Combine(stagingDirectory, "BepInEx");

        if (!Directory.Exists(sourceBepInEx))
            throw new InvalidDataException("The BepInEx archive does not contain a BepInEx directory.");

        var bepInExRoot = Path.Combine(profileRoot, "BepInEx");

        if (Directory.Exists(bepInExRoot))
            Directory.Delete(bepInExRoot, recursive: true);

        CopyDirectory(sourceBepInEx, bepInExRoot);
        await doorstopService.EnsureAsync(game, stagingDirectory, cancellationToken);

        Directory.CreateDirectory(profileRoot);
        await File.WriteAllTextAsync(
            Path.Combine(profileRoot, "bepinex.version"),
            BepInExCatalog.Current.Version,
            cancellationToken);

        return new BepInExInstallation
        {
            Version = BepInExCatalog.Current.Version,
            RootPath = bepInExRoot,
            PreloaderPath = Path.Combine(bepInExRoot, "core", "BepInEx.Preloader.dll"),
        };
    }

    /// <inheritdoc />
    public async Task<BepInExInstallation?> GetAsync(
        string profileRoot,
        CancellationToken cancellationToken = default)
    {
        var bepInExRoot = Path.Combine(profileRoot, "BepInEx");
        var preloaderPath = Path.Combine(bepInExRoot, "core", "BepInEx.Preloader.dll");

        if (!File.Exists(preloaderPath))
            return null;

        var versionPath = Path.Combine(profileRoot, "bepinex.version");
        var version = File.Exists(versionPath)
            ? (await File.ReadAllTextAsync(versionPath, cancellationToken)).Trim()
            : "";

        return new BepInExInstallation
        {
            Version = string.IsNullOrWhiteSpace(version) ? "unknown" : version,
            RootPath = bepInExRoot,
            PreloaderPath = preloaderPath,
        };
    }

    /// <inheritdoc />
    public Task RemoveAsync(string profileRoot, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var bepInExRoot = Path.Combine(profileRoot, "BepInEx");

        if (Directory.Exists(bepInExRoot))
            Directory.Delete(bepInExRoot, recursive: true);

        var versionPath = Path.Combine(profileRoot, "bepinex.version");

        if (File.Exists(versionPath))
            File.Delete(versionPath);

        return Task.CompletedTask;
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
            $"BepInEx archive hash mismatch. Expected {expectedSha256}, got {actual}.");
    }

    private static void CopyDirectory(string source, string destination)
    {
        Directory.CreateDirectory(destination);

        foreach (var file in Directory.GetFiles(source))
        {
            var target = Path.Combine(destination, Path.GetFileName(file));
            File.Copy(file, target, overwrite: true);
        }

        foreach (var directory in Directory.GetDirectories(source))
        {
            var target = Path.Combine(destination, Path.GetFileName(directory));
            CopyDirectory(directory, target);
        }
    }
}
