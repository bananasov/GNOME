using Gnome.Models.BepInEx;

namespace Gnome.Services.BepInEx;

/// <summary>
/// Provides the pinned BepInEx release catalog.
/// </summary>
public static class BepInExCatalog
{
    /// <summary>
    /// Gets the current pinned BepInEx release.
    /// </summary>
    /// <value>The pinned BepInEx release.</value>
    public static BepInExRelease Current { get; } = new()
    {
        Version = "5.4.23.6",
        Assets =
        [
            new BepInExAsset
            {
                Platform = BepInExPlatform.WindowsX64,
                FileName = "BepInEx_win_x64_5.4.23.6.zip",
                DownloadUrl = new Uri("https://github.com/BepInEx/BepInEx/releases/download/v5.4.23.6/BepInEx_win_x64_5.4.23.6.zip"),
                Sha256 = "6c57a714a892efb4e9e1fef63d608a3391f30ec984031c465404e4ee381a0755",
            },
            new BepInExAsset
            {
                Platform = BepInExPlatform.LinuxX64,
                FileName = "BepInEx_linux_x64_5.4.23.6.zip",
                DownloadUrl = new Uri("https://github.com/BepInEx/BepInEx/releases/download/v5.4.23.6/BepInEx_linux_x64_5.4.23.6.zip"),
                Sha256 = "f8ac87a97fb1ef85451c04ace1fddb7dd7eb0b079c179b989d6bc462c98bd365",
            },
            new BepInExAsset
            {
                Platform = BepInExPlatform.MacOSUniversal,
                FileName = "BepInEx_macos_universal_5.4.23.6.zip",
                DownloadUrl = new Uri("https://github.com/BepInEx/BepInEx/releases/download/v5.4.23.6/BepInEx_macos_universal_5.4.23.6.zip"),
                Sha256 = "2e711e21f6570da964fce4654b1976500dbe043f61778bce0008500078564638",
            },
        ],
    };

    /// <summary>
    /// Gets the current platform.
    /// </summary>
    /// <returns>The BepInEx platform for the current operating system.</returns>
    /// <exception cref="PlatformNotSupportedException">The current operating system is not supported.</exception>
    public static BepInExPlatform GetCurrentPlatform()
    {
        if (OperatingSystem.IsWindows())
            return BepInExPlatform.WindowsX64;

        if (OperatingSystem.IsLinux())
            return BepInExPlatform.LinuxX64;

        if (OperatingSystem.IsMacOS())
            return BepInExPlatform.MacOSUniversal;

        throw new PlatformNotSupportedException("Unsupported operating system.");
    }

    /// <summary>
    /// Gets a release asset for a platform.
    /// </summary>
    /// <param name="platform">The target platform.</param>
    /// <returns>The release asset.</returns>
    /// <exception cref="NotSupportedException">No asset exists for the platform.</exception>
    public static BepInExAsset GetAsset(BepInExPlatform platform)
    {
        var assets = Current.Assets;

        for (var i = 0; i < assets.Count; i++)
        {
            if (assets[i].Platform == platform)
                return assets[i];
        }

        throw new NotSupportedException($"No BepInEx asset is available for platform '{platform}'.");
    }
}
