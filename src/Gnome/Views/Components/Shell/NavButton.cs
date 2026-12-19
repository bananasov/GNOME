using Goo;
using Gnome.Views.Components.Icons;

namespace Gnome.Views.Components.Shell;

public sealed class NavButton : View
{
    public SvgSource Source { get; init; } = LucideIcons.CircleUser;
    public bool Active { get; init; }
    public Action OnClick { get; init; } = static () => { };
    public string AccessibilityName { get; init; } = "";

    protected override Blob Build()
    {
        var theme = Theme.Read()!;
        var activeBackground = theme.Get(GnomeTheme.SelectedBackground);
        var activeColor = theme.Get(GnomeTheme.Primary);
        var idleColor = theme.Get(GnomeTheme.TextMuted);
        var background = Active ? activeBackground : Color.Transparent;
        var color = Active ? activeColor : idleColor;


        return new Button
        {
            Width = 40,
            Height = 40,
            MinWidth = 40,
            MinHeight = 40,
            Padding = 0,
            Gap = 0,
            FlexDirection = FlexDirection.Row,
            AlignItems = AlignItems.Center,
            AlignContent = AlignContent.Center,
            JustifyContent = JustifyContent.Center,
            BackgroundColor = background,
            BorderRadius = 10,
            Cursor = Cursor.Pointer,
            Color = color,
            AccessibilityName = AccessibilityName,
            AccessibilityRole = AccessibilityRole.Button,
            OnClick = OnClick,
            HoverStyle = new Style
            {
                BackgroundColor = Active ? activeBackground : theme.Get(GnomeTheme.SurfaceRaised),
                Color = Active ? activeColor : theme.Get(GnomeTheme.Text),
            },
            ActiveStyle = new Style
            {
                BackgroundColor = Active ? activeBackground : theme.Get(GnomeTheme.SurfaceRaised),
                Color = Active ? activeColor : theme.Get(GnomeTheme.Text),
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
                    Size = 20,
                    Color = color,
                },
            ],
        };
    }
}
