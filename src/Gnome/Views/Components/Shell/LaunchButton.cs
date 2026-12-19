using Goo;
using Gnome.Views.Components.Icons;

namespace Gnome.Views.Components.Shell;

public sealed class LaunchButton : View
{
    public Action OnClick { get; init; } = static () => { };

    protected override Blob Build()
    {
        var theme = Theme.Read()!;
        var accent = theme.Get(GnomeTheme.Primary);

        return new Button
        {
            Height = 36,
            Padding = Edges.Horizontal(10),
            Gap = 8,
            FlexDirection = FlexDirection.Row,
            AlignItems = AlignItems.Center,
            JustifyContent = JustifyContent.Start,
            BackgroundColor = theme.Get(GnomeTheme.Surface),
            BorderRadius = 10,
            Cursor = Cursor.Pointer,
            Color = accent,
            AccessibilityName = "Launch",
            AccessibilityRole = AccessibilityRole.Button,
            OnClick = OnClick,
            HoverStyle = new Style
            {
                BackgroundColor = theme.Get(GnomeTheme.SurfaceRaised),
            },
            ActiveStyle = new Style
            {
                BackgroundColor = theme.Get(GnomeTheme.SurfacePressed),
            },
            FocusStyle = new Style
            {
                OutlineWidth = 2,
                OutlineColor = theme.Get(GnomeTheme.Primary),
                OutlineOffset = -2,
            },
            Children =
            [
                new Icon
                {
                    Source = LucideIcons.Play,
                    Size = 20,
                    Color = accent,
                },
                new Text
                {
                    Content = "Launch",
                    FontSize = 14,
                    FontWeight = 600,
                    Color = accent,
                },
            ],
        };
    }
}
