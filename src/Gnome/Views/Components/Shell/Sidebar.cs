using Goo;
using Gnome.ViewModels;
using Gnome.Views.Components.Icons;

namespace Gnome.Views.Components.Shell;

public sealed class Sidebar : View
{
    public NavPage Current { get; init; }
    public Action<NavPage> OnNavigate { get; init; } = static _ => { };

    protected override Blob Build()
    {
        var theme = Theme.Read()!;

        return new Column
        {
            Width = 56,
            Height = Length.Percent(100),
            AlignItems = AlignItems.Center,
            Padding = Edges.Vertical(12),
            Gap = 8,
            BackgroundColor = theme.Get(GnomeTheme.Surface),
            BorderWidth = Edges.Only(right: 1),
            BorderColor = theme.Get(GnomeTheme.Border),
            Children =
            [
                new NavButton
                {
                    Source = LucideIcons.CircleUser,
                    Active = Current == NavPage.Profile,
                    AccessibilityName = "Profile",
                    OnClick = () => OnNavigate(NavPage.Profile),
                },
                new NavButton
                {
                    Source = LucideIcons.Search,
                    Active = Current == NavPage.Discovery,
                    AccessibilityName = "Discovery",
                    OnClick = () => OnNavigate(NavPage.Discovery),
                },
                new Container { Flex = 1 },
                new NavButton
                {
                    Source = LucideIcons.Settings,
                    Active = Current == NavPage.Settings,
                    AccessibilityName = "Settings",
                    OnClick = () => OnNavigate(NavPage.Settings),
                },
            ],
        };
    }
}
