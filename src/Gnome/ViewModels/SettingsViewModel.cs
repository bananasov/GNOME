using Goo;
using Gnome.Models.BepInEx;
using Gnome.Models.Game;

namespace Gnome.ViewModels;

public sealed class SettingsViewModel
{
    public State<GameInstallation?> Game { get; } = new(null);
    public State<BepInExInstallation?> BepInEx { get; } = new(null);
    public State<DoorstopInstallation?> Doorstop { get; } = new(null);
    public State<bool> IsBusy { get; } = new(false);
    public State<string?> Error { get; } = new(null);

    public void SetGame(GameInstallation? value) => Game.Set(value);

    public void SetBepInEx(BepInExInstallation? value) => BepInEx.Set(value);

    public void SetDoorstop(DoorstopInstallation? value) => Doorstop.Set(value);

    public void SetBusy(bool value) => IsBusy.Set(value);

    public void SetError(string? value) => Error.Set(value);
}
