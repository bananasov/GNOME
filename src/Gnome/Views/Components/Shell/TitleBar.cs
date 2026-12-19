using Goo;
using Gnome.Views.Components.Common;
using Gnome.Views.Components.Icons;

namespace Gnome.Views.Components.Shell;

public sealed class TitleBar : Cell
{
    protected override void Mounted()
    {
        Host.TitlebarDoubleClicked += OnTitlebarDoubleClicked;
    }

    protected override void Unmounting()
    {
        Host.TitlebarDoubleClicked -= OnTitlebarDoubleClicked;
    }

    private bool OnTitlebarDoubleClicked(Point point)
    {
        ToggleMaximize();
        return true;
    }

    private void ToggleMaximize()
    {
        Host.State = Host.State == WindowState.Maximized
            ? WindowState.Normal
            : WindowState.Maximized;
    }

    protected override Blob Build()
    {
        var theme = Theme.Read()!;
        var maximized = Host.State == WindowState.Maximized;

        return new Row
        {
            Width = Length.Percent(100),
            Height = 40,
            AlignItems = AlignItems.Center,
            BackgroundColor = theme.Get(GnomeTheme.Surface),
            BorderWidth = Edges.Only(bottom: 1),
            BorderColor = theme.Get(GnomeTheme.Border),
            DragsWindow = true,
            Children =
            [
                BuildTitle(theme),
                new Container { Flex = 1 },
                BuildWindowControls(theme, maximized),
            ],
        };
    }

    private static Text BuildTitle(Theme theme)
    {
        return new Text
        {
            Content = "Gnome",
            FontSize = 14,
            FontWeight = 600,
            Color = theme.Get(GnomeTheme.Text),
            Margin = Edges.Only(left: 16),
            FlexShrink = 0,
        };
    }

    private Row BuildWindowControls(Theme _theme, bool maximized)
    {
        return new Row
        {
            Gap = 4,
            Padding = Edges.Only(right: 8),
            Children =
            [
                new IconButton
                {
                    Source = LucideIcons.Minus,
                    AccessibilityName = "Minimize",
                    OnClick = () => Host.State = WindowState.Minimized,
                },
                new IconButton
                {
                    Source = maximized ? LucideIcons.Copy : LucideIcons.Square,
                    AccessibilityName = maximized ? "Restore" : "Maximize",
                    MaximizesWindow = true,
                    OnClick = ToggleMaximize,
                },
                new IconButton
                {
                    Source = LucideIcons.X,
                    AccessibilityName = "Close",
                    Danger = true,
                    OnClick = Host.Close,
                },
            ],
        };
    }
}
