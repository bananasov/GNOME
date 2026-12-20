using Goo;

namespace Gnome.Views.Components.Common;

public sealed class ToggleSwitch : View
{
    public ElementHandle? Handle { get; init; }
    public bool Value { get; init; }
    public Action<bool>? OnChange { get; init; }
    public string? Label { get; init; }
    public string? Description { get; init; }
    public bool Disabled { get; init; }
    public string? AccessibilityName { get; init; }
    public double TrackWidth { get; init; } = 36;
    public double TrackHeight { get; init; } = 20;
    public double ThumbSize { get; init; } = 16;

    protected override Blob Build()
    {
        var theme = Theme.Read()!;
        var accent = theme.Get(GnomeTheme.Primary);
        var hasLabel = Label is not null;
        var trackHandle = hasLabel ? null : new ElementHandle();
        var inset = Math.Max(0, (TrackHeight - ThumbSize) / 2);

        var thumb = new Container
        {
            Width = ThumbSize,
            Height = ThumbSize,
            MinWidth = ThumbSize,
            MinHeight = ThumbSize,
            BorderRadius = ThumbSize / 2,
            BackgroundColor = Disabled
                ? theme.Get(GnomeTheme.TextMuted)
                : Value
                    ? theme.Get(GnomeTheme.Background)
                    : theme.Get(GnomeTheme.TextMuted),
            HitTestSelf = false,
        };

        var track = new Container
        {
            Handle = trackHandle,
            Width = TrackWidth,
            Height = TrackHeight,
            MinWidth = TrackWidth,
            MinHeight = TrackHeight,
            Padding = Edges.Only(left: inset, top: inset, right: inset, bottom: inset),
            FlexDirection = FlexDirection.Row,
            AlignItems = AlignItems.Center,
            JustifyContent = Value ? JustifyContent.End : JustifyContent.Start,
            BackgroundColor = Value
                ? Disabled
                    ? accent.WithOpacity(0.4)
                    : accent
                : theme.Get(GnomeTheme.SurfaceRaised),
            BorderWidth = 1,
            BorderColor = Value ? accent : theme.Get(GnomeTheme.Border),
            BorderRadius = TrackHeight / 2,
            HitTestSelf = false,
            Children = [thumb],
        };

        var rootChildren = new List<Blob> { track };

        if (Label is not null)
        {
            if (Description is not null)
            {
                rootChildren.Add(new Column
                {
                    Gap = 2,
                    FlexShrink = 1,
                    MinWidth = 0,
                    Children =
                    [
                        new Text
                        {
                            Content = Label,
                            FontSize = 14,
                            Color = theme.Get(GnomeTheme.Text),
                        },
                        new Text
                        {
                            Content = Description,
                            FontSize = 12,
                            Color = theme.Get(GnomeTheme.TextMuted),
                        },
                    ],
                });
            }
            else
            {
                rootChildren.Add(new Text
                {
                    Content = Label,
                    FontSize = 14,
                    Color = theme.Get(GnomeTheme.Text),
                });
            }
        }

        return new Button
        {
            Handle = Handle,
            Width = hasLabel ? null : Length.Auto,
            Height = hasLabel ? null : TrackHeight,
            Padding = Edges.Horizontal(0),
            Gap = 8,
            FlexDirection = FlexDirection.Row,
            AlignItems = AlignItems.Center,
            BackgroundColor = Color.Transparent,
            BorderWidth = 0,
            Cursor = Disabled ? Cursor.Default : Cursor.Pointer,
            Disabled = Disabled,
            OnClick = Disabled || OnChange is null
                ? null
                : () => OnChange(!Value),
            Accessibility = new Accessibility
            {
                Role = AccessibilityRole.Switch,
                Name = AccessibilityName ?? Label ?? "",
                Description = Description ?? "",
                Checked = Value ? AccessibilityChecked.True : AccessibilityChecked.False,
            },
            FocusTarget = hasLabel ? null : trackHandle,
            FocusStyle = hasLabel
                ? new Style
                {
                    OutlineWidth = 2,
                    OutlineColor = accent,
                    OutlineOffset = 2,
                }
                : new Style
                {
                    OutlineWidth = 0,
                },
            HoverStyle = hasLabel && !Disabled
                ? new Style
                {
                    BackgroundColor = theme.Get(GnomeTheme.SurfaceRaised),
                }
                : null,
            Children = rootChildren,
        };
    }
}
