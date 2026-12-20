using Goo;
using Gnome.Models.BepInEx;
using Gnome.Services.BepInEx;
using Gnome.Services.Game;
using Gnome.Services.Profiles;
using Gnome.Services.Storage;
using Gnome.ViewModels;
using Gnome.Views.Components;
using Gnome.Views.Components.BepInEx;
using Gnome.Views.Components.Settings;

namespace Gnome.Views;

public sealed class SettingsView : Cell
{
    public SettingsViewModel ViewModel { get; init; } = default!;
    public IProfileService ProfileService { get; init; } = default!;
    public IGameLocator GameLocator { get; init; } = default!;
    public IBepInExService BepInExService { get; init; } = default!;
    public IDoorstopService DoorstopService { get; init; } = default!;
    public Action<BepInExInstallation?>? OnBepInExChanged { get; init; }

    protected override void Mounted()
    {
        Load();
    }

    private void Load()
    {
        Run(async token =>
        {
            ViewModel.SetBusy(true);
            ViewModel.SetError(null);

            try
            {
                var game = await GameLocator.LocateAsync(token);
                ViewModel.SetGame(game);

                var active = await ProfileService.GetActiveAsync(token);

                if (active is not null)
                {
                    var profileRoot = GnomePaths.GetProfileDirectory(active.Id);
                    var bepInEx = await BepInExService.GetAsync(profileRoot, token);
                    ViewModel.SetBepInEx(bepInEx);
                    OnBepInExChanged?.Invoke(bepInEx);
                }
                else
                {
                    ViewModel.SetBepInEx(null);
                    OnBepInExChanged?.Invoke(null);
                }

                if (game is not null)
                {
                    var doorstop = await DoorstopService.GetAsync(game, token);
                    ViewModel.SetDoorstop(doorstop);
                }
                else
                {
                    ViewModel.SetDoorstop(null);
                }
            }
            catch (OperationCanceledException)
            {
            }
            catch (Exception ex)
            {
                ViewModel.SetError(ex.Message);
            }
            finally
            {
                ViewModel.SetBusy(false);
            }
        }, latest: "load-settings");
    }

    private void InstallBepInEx()
    {
        Run(async token =>
        {
            ViewModel.SetBusy(true);
            ViewModel.SetError(null);

            try
            {
                var game = ViewModel.Game.Value ?? await GameLocator.LocateAsync(token)
                    ?? throw new InvalidOperationException("Nuclear Option was not found.");
                var active = await ProfileService.GetActiveAsync(token)
                    ?? throw new InvalidOperationException("No active profile.");
                var profileRoot = GnomePaths.GetProfileDirectory(active.Id);
                var installation = await BepInExService.InstallAsync(
                    game,
                    profileRoot,
                    BepInExCatalog.GetCurrentPlatform(),
                    token);

                await ProfileService.SaveAsync(
                    active with { BepInExVersion = installation.Version },
                    token);
                ViewModel.SetBepInEx(installation);
                OnBepInExChanged?.Invoke(installation);
                var doorstop = await DoorstopService.GetAsync(game, token);
                ViewModel.SetDoorstop(doorstop);
            }
            catch (OperationCanceledException)
            {
            }
            catch (Exception ex)
            {
                ViewModel.SetError(ex.Message);
            }
            finally
            {
                ViewModel.SetBusy(false);
            }
        }, latest: "install-bepinex");
    }

    protected override Blob Build()
    {
        var theme = Theme.Read()!;
        var vm = ViewModel;
        var children = new List<Blob>
        {
            new GamePathCard
            {
                Game = vm.Game.Value,
            },
        };

        if (vm.BepInEx.Value is null)
        {
            children.Add(new BepInExStatusCard
            {
                BepInEx = null,
                Doorstop = vm.Doorstop.Value,
                IsBusy = vm.IsBusy.Value,
                OnInstall = InstallBepInEx,
            });
        }

        if (vm.Error.Value is { } error)
        {
            children.Add(new Text
            {
                Content = error,
                FontSize = 13,
                Color = theme.Get(GnomeTheme.Danger),
            });
        }

        return new Column
        {
            Width = Length.Percent(100),
            Height = Length.Percent(100),
            Gap = 12,
            Children = children,
        };
    }
}
