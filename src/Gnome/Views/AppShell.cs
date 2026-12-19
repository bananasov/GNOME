using Goo;
using Gnome.Models;
using Gnome.Services;
using Gnome.ViewModels;
using Gnome.Views.Components;
using Gnome.Views.Components.Shell;

namespace Gnome.Views;

public sealed class AppShell : Cell, IDisposable
{
    private readonly HomeViewModel home = new(SampleMods.Create());
    private readonly DiscoveryViewModel discovery = new();
    private readonly ModManifestService manifestService = new();
    private NavPage currentPage = NavPage.Profile;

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
    }

    private static Row BuildLaunchRow(Theme theme)
    {
        return new Row
        {
            Padding = Edges.Only(left: 8, top: 8, right: 16, bottom: 8),
            AlignItems = AlignItems.Center,
            BackgroundColor = theme.Get(GnomeTheme.Surface),
            BorderWidth = Edges.Only(bottom: 1),
            BorderColor = theme.Get(GnomeTheme.Border),
            Children =
            [
                new LaunchButton(),
                new Container
                {
                    Width = 1,
                    Height = 20,
                    Margin = Edges.Only(left: 8),
                    BackgroundColor = Color.Transparent,
                },
            ],
        };
    }

    private Row BuildMain(Theme theme)
    {
        Blob content = currentPage switch
        {
            NavPage.Profile => Mount(
                () => new HomeView
                {
                    ViewModel = home,
                },
                "home"),
            NavPage.Discovery => Mount(
                () => new DiscoveryView
                {
                    ViewModel = discovery,
                    ManifestService = manifestService,
                },
                "discovery"),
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
                    Current = currentPage,
                    OnNavigate = page => { currentPage = page; },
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
        var title = currentPage == NavPage.Discovery ? "Discovery" : "Settings";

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
