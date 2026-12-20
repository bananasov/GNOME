using System.Diagnostics;
using Gnome.Models.Game;
using Gnome.Models.Profiles;
using Gnome.Services.BepInEx;
using Gnome.Services.Storage;

namespace Gnome.Services.Game;

/// <summary>
/// Launches the game with a profile.
/// </summary>
/// <param name="bepInExService">The BepInEx service.</param>
/// <param name="doorstopService">The Doorstop service.</param>
public sealed class GameLaunchService(
    IBepInExService bepInExService,
    IDoorstopService doorstopService) : IGameLaunchService
{
    /// <inheritdoc />
    public async Task LaunchAsync(
        GameInstallation game,
        GameProfile profile,
        CancellationToken cancellationToken = default)
    {
        var profileRoot = GnomePaths.GetProfileDirectory(profile.Id);
        var bepInEx = await bepInExService.GetAsync(profileRoot, cancellationToken)
            ?? throw new InvalidOperationException("BepInEx is not installed in this profile.");
        var doorstop = await doorstopService.GetAsync(game, cancellationToken)
            ?? throw new InvalidOperationException("The Doorstop proxy is not installed in the game directory.");

        var startInfo = new ProcessStartInfo
        {
            FileName = game.ExecutablePath,
            WorkingDirectory = game.RootPath,
            UseShellExecute = false,
        };

        if (doorstop.SupportsCliOverrides)
        {
            startInfo.ArgumentList.Add("--doorstop-enabled");
            startInfo.ArgumentList.Add("true");
            startInfo.ArgumentList.Add("--doorstop-target-assembly");
            startInfo.ArgumentList.Add(bepInEx.PreloaderPath);
        }
        else
        {
            startInfo.Environment["DOORSTOP_ENABLE"] = "TRUE";
            startInfo.Environment["DOORSTOP_TARGET_ASSEMBLY"] = bepInEx.PreloaderPath;
        }

        _ = Process.Start(startInfo);
    }
}
