using Goo;
using Gnome.Models;
using Gnome.Services;
using Gnome.Services.BepInEx;
using Gnome.Services.Game;
using Gnome.Services.Mods;
using Gnome.Services.Profiles;
using Gnome.Services.Settings;
using Gnome.Services.Storage;
using Gnome.ViewModels;
using Gnome.Views.Components;
using Gnome.Views.Components.Shell;

namespace Gnome.Views;

public sealed class AppShell : Cell, IDisposable
{
    private readonly ProfileViewModel profile = new(SampleMods.Create());
    private readonly DiscoveryViewModel discovery = new();
    private readonly SettingsViewModel settings = new();
    private readonly ModManifestService manifestService = new();
    private readonly ProfileService profileService;
    private readonly GameLocator gameLocator = new();
    private readonly DoorstopService doorstopService;
    private readonly BepInExService bepInExService;
    private readonly ModInstallService modInstallService;
    private readonly GameLaunchService gameLaunchService;
    private readonly State<NavPage> currentPage = new(NavPage.Profile);

    public AppShell()
    {
        var settingsService = new SettingsService();
        profileService = new ProfileService(settingsService);
        doorstopService = new DoorstopService();
        bepInExService = new BepInExService(doorstopService: doorstopService);
        modInstallService = new ModInstallService(profileService);
        gameLaunchService = new GameLaunchService(bepInExService, doorstopService);
    }

    protected override void Mounted() => LoadProfiles();

    protected override Blob Build()
    {
        var theme = Theme.Read()!;

        return new Column
        {
            Width = Length.Percent(100),
            Height = Length.Percent(100),
            BackgroundColor = theme.Get(GnomeTheme.Background),
            Color = theme.Get(GnomeTheme.Text),
            Children =
            [
                Mount<TitleBar>("titlebar"),
                BuildLaunchRow(theme),
                BuildMain(theme),
            ],
        };
    }

    public void Dispose()
    {
        manifestService.Dispose();
        bepInExService.Dispose();
        modInstallService.Dispose();
    }

    private void LoadProfiles()
    {
        Run(async token =>
        {
            try
            {
                var profiles = await profileService.GetProfilesAsync(token);

                if (profiles.Count == 0)
                {
                    var created = await profileService.CreateAsync("Default", token);
                    profiles = [created];
                }

                var active = await profileService.GetActiveAsync(token);
                profile.SetProfiles(profiles);
                profile.SetActiveProfile(active?.Id ?? "");
                profile.SetInstalledMods(active?.Mods ?? []);

                if (active is not null)
                {
                    var bepInEx = await bepInExService.GetAsync(
                        GnomePaths.GetProfileDirectory(active.Id),
                        token);
                    profile.SetBepInEx(bepInEx);
                    settings.SetBepInEx(bepInEx);
                }
                else
                {
                    profile.SetBepInEx(null);
                    settings.SetBepInEx(null);
                }
            }
            catch (OperationCanceledException)
            {
            }
            catch (Exception ex)
            {
                profile.SetError(ex.Message);
            }
        }, latest: "load-profiles");
    }

    private void OnProfileChange(string profileId)
    {
        Run(async token =>
        {
            try
            {
                await profileService.SetActiveAsync(profileId, token);
                profile.SetActiveProfile(profileId);
                var active = await profileService.GetAsync(profileId, token);
                profile.SetInstalledMods(active?.Mods ?? []);
                var bepInEx = await bepInExService.GetAsync(
                    GnomePaths.GetProfileDirectory(profileId),
                    token);
                profile.SetBepInEx(bepInEx);
                settings.SetBepInEx(bepInEx);
            }
            catch (OperationCanceledException)
            {
            }
            catch (Exception ex)
            {
                profile.SetError(ex.Message);
            }
        }, latest: "set-active-profile");
    }

    private void CreateProfile(string name)
    {
        Run(async token =>
        {
            try
            {
                var created = await profileService.CreateAsync(name, token);
                await profileService.SetActiveAsync(created.Id, token);
                var profiles = await profileService.GetProfilesAsync(token);
                profile.SetProfiles(profiles);
                profile.SetActiveProfile(created.Id);
                profile.SetInstalledMods(created.Mods);
                var bepInEx = await bepInExService.GetAsync(
                    GnomePaths.GetProfileDirectory(created.Id),
                    token);
                profile.SetBepInEx(bepInEx);
                settings.SetBepInEx(bepInEx);
            }
            catch (OperationCanceledException)
            {
            }
            catch (Exception ex)
            {
                profile.SetError(ex.Message);
            }
        }, latest: "create-profile");
    }

    private void DeleteProfile(string profileId)
    {
        Run(async token =>
        {
            try
            {
                await profileService.DeleteAsync(profileId, token);
                var profiles = await profileService.GetProfilesAsync(token);

                if (profiles.Count == 0)
                {
                    var created = await profileService.CreateAsync("Default", token);
                    profiles = [created];
                }

                var active = await profileService.GetActiveAsync(token);

                if (active is null)
                {
                    await profileService.SetActiveAsync(profiles[0].Id, token);
                    active = profiles[0];
                }

                profile.SetProfiles(profiles);
                profile.SetActiveProfile(active.Id);
                profile.SetInstalledMods(active.Mods);
                var bepInEx = await bepInExService.GetAsync(
                    GnomePaths.GetProfileDirectory(active.Id),
                    token);
                profile.SetBepInEx(bepInEx);
                settings.SetBepInEx(bepInEx);
            }
            catch (OperationCanceledException)
            {
            }
            catch (Exception ex)
            {
                profile.SetError(ex.Message);
            }
        }, latest: "delete-profile");
    }

    private void RefreshActiveProfile()
    {
        Run(async token =>
        {
            try
            {
                var active = await profileService.GetActiveAsync(token);
                profile.SetInstalledMods(active?.Mods ?? []);
                var bepInEx = active is null
                    ? null
                    : await bepInExService.GetAsync(
                        GnomePaths.GetProfileDirectory(active.Id),
                        token);
                profile.SetBepInEx(bepInEx);
                settings.SetBepInEx(bepInEx);
            }
            catch (OperationCanceledException)
            {
            }
            catch (Exception ex)
            {
                profile.SetError(ex.Message);
            }
        }, latest: "refresh-profile");
    }

    private void LaunchActiveProfile()
    {
        Run(async token =>
        {
            try
            {
                var active = await profileService.GetActiveAsync(token)
                    ?? throw new InvalidOperationException("No active profile.");
                var game = await gameLocator.LocateAsync(token)
                    ?? throw new InvalidOperationException("Nuclear Option was not found.");
                await gameLaunchService.LaunchAsync(game, active, token);
            }
            catch (OperationCanceledException)
            {
            }
            catch (Exception ex)
            {
                profile.SetError(ex.Message);
            }
        }, latest: "launch-game");
    }

    private Row BuildLaunchRow(Theme theme) => new()
    {
        Padding = Edges.Only(left: 8, top: 8, right: 16, bottom: 8),
        AlignItems = AlignItems.Center,
        BackgroundColor = theme.Get(GnomeTheme.Surface),
        BorderWidth = Edges.Only(bottom: 1),
        BorderColor = theme.Get(GnomeTheme.Border),
        Children =
            [
                new LaunchButton
                {
                    OnClick = LaunchActiveProfile,
                },
                new Container
                {
                    Width = 1,
                    Height = 24,
                    Margin = Edges.Horizontal(8),
                    BackgroundColor = theme.Get(GnomeTheme.Border),
                },
                Mount<ProfileSelectorProps, ProfileSelector>(
                    new ProfileSelectorProps
                    {
                        Profiles = profile.Profiles.Value,
                        ActiveProfileId = profile.ActiveProfileId.Value,
                        OnProfileChange = OnProfileChange,
                        OnCreate = CreateProfile,
                        OnDelete = DeleteProfile,
                    },
                    "profile-selector"),
            ],
    };

    private Row BuildMain(Theme theme)
    {
        Blob content = currentPage.Value switch
        {
            NavPage.Profile => Mount(
                () => new ProfileView
                {
                    ViewModel = profile,
                    ProfileService = profileService,
                    ModInstallService = modInstallService,
                },
                "profile"),
            NavPage.Discovery => Mount(
                () => new DiscoveryView
                {
                    ViewModel = discovery,
                    ManifestService = manifestService,
                    ModInstallService = modInstallService,
                    ProfileService = profileService,
                    OnModInstalled = RefreshActiveProfile,
                    OnManifestsLoaded = manifests => profile.SetManifests(manifests),
                },
                "discovery"),
            NavPage.Settings => Mount(
                () => new SettingsView
                {
                    ViewModel = settings,
                    ProfileService = profileService,
                    GameLocator = gameLocator,
                    BepInExService = bepInExService,
                    DoorstopService = doorstopService,
                    OnBepInExChanged = value => profile.SetBepInEx(value),
                },
                "settings"),
            _ => BuildPlaceholder(theme),
        };

        return new Row
        {
            Flex = 1,
            MinHeight = 0,
            Children =
            [
                new Sidebar
                {
                    Current = currentPage.Value,
                    OnNavigate = page => currentPage.Set(page),
                },
                new Container
                {
                    Flex = 1,
                    MinWidth = 0,
                    Padding = 16,
                    Children = [content],
                },
            ],
        };
    }

    private Container BuildPlaceholder(Theme theme)
    {
        var title = currentPage.Value == NavPage.Discovery ? "Discovery" : "Settings";

        return new Container
        {
            Flex = 1,
            AlignItems = AlignItems.Center,
            JustifyContent = JustifyContent.Center,
            Children =
            [
                new Text
                {
                    Content = title,
                    FontSize = 16,
                    Color = theme.Get(GnomeTheme.TextMuted),
                },
            ],
        };
    }
}
