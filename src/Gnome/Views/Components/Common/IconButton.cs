using Goo;
using Gnome.Views.Components.Icons;

namespace Gnome.Views.Components.Common;

public sealed class IconButton : View
{
    public SvgSource Source { get; init; } = LucideIcons.X;
    public Action OnClick { get; init; } = static () => { };
    public string AccessibilityName { get; init; } = "";
    public bool Danger { get; init; }
    public bool MaximizesWindow { get; init; }
    public double Size { get; init; } = 32;
    public double IconSize { get; init; } = 16;

    protected override Blob Build()
    {
        var theme = Theme.Read()!;
        var idleColor = theme.Get(GnomeTheme.TextMuted);
        var hoverColor = Danger ? theme.Get(GnomeTheme.Danger) : theme.Get(GnomeTheme.Text);
        var hoverBackground = Danger
            ? theme.Get(GnomeTheme.Danger).WithOpacity(0.18)
            : theme.Get(GnomeTheme.SurfaceRaised);

        return new Button
        {
            Width = Size,
            Height = Size,
            MinWidth = Size,
            MinHeight = Size,
            Padding = 0,
            Gap = 0,
            FlexDirection = FlexDirection.Row,
            AlignItems = AlignItems.Center,
            AlignContent = AlignContent.Center,
            JustifyContent = JustifyContent.Center,
            BackgroundColor = Color.Transparent,
            BorderRadius = 8,
            Cursor = Cursor.Pointer,
            Color = idleColor,
            AccessibilityName = AccessibilityName,
            AccessibilityRole = AccessibilityRole.Button,
            MaximizesWindow = MaximizesWindow,
            OnClick = OnClick,
            HoverStyle = new Style
            {
                BackgroundColor = hoverBackground,
                Color = hoverColor,
            },
            ActiveStyle = new Style
            {
                BackgroundColor = hoverBackground,
                Color = hoverColor,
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
                    Source = Source,
                    Size = IconSize,
                    Color = idleColor,
                },
            ],
        };
    }
}
