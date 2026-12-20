using Goo;
using Gnome.Views.Components.Icons;

namespace Gnome.Views.Components.Inputs;

public sealed class Select : Cell<SelectProps>
{
    private readonly ElementHandle anchor = new();
    private bool open;

    protected override Blob Build()
    {
        var theme = Theme.Read()!;
        var current = ResolveCurrentOption();

        var rootChildren = new List<Blob>
        {
            BuildTrigger(theme, current),
        };

        if (open)
            rootChildren.Add(BuildPopup(theme));

        return new Container
        {
            Width = Props.Width is { } width ? Length.Px(width) : null,
            Flex = Props.Flex,
            MinWidth = Props.Flex is not null ? Length.Px(0) : null,
            FlexDirection = FlexDirection.Column,
            Children = rootChildren,
        };
    }

    private SelectOption ResolveCurrentOption()
    {
        var current = Props.Options.FirstOrDefault(option => option.Value == Props.Value);
        return !string.IsNullOrEmpty(current.Label)
            ? current
            : new SelectOption { Value = Props.Value, Label = Props.Value };
    }

    private Button BuildTrigger(Theme theme, SelectOption current)
    {
        var flat = Props.Flat;
        var children = new List<Blob>();

        if (Props.LeadingIcon is not null)
        {
            children.Add(new Icon
            {
                Source = Props.LeadingIcon,
                Size = 16,
                Color = theme.Get(GnomeTheme.TextMuted),
            });
        }

        children.Add(new Text
        {
            Content = current.Label,
            Flex = 1,
            MinWidth = 0,
            FontSize = 14,
            Color = theme.Get(GnomeTheme.Text),
            TextWrap = TextWrap.NoWrap,
            TextTrimming = TextTrimming.Ellipsis,
        });

        children.Add(new Icon
        {
            Source = LucideIcons.ChevronDown,
            Size = 16,
            Color = theme.Get(GnomeTheme.TextMuted),
        });

        return new Button
        {
            Handle = anchor,
            Width = Length.Percent(100),
            Height = flat ? 36 : 38,
            FlexDirection = FlexDirection.Row,
            AlignItems = AlignItems.Center,
            Gap = 8,
            Padding = flat ? Edges.Horizontal(10) : Edges.Horizontal(12),
            BackgroundColor = flat ? Color.Transparent : theme.Get(GnomeTheme.Surface),
            BorderWidth = flat ? 0 : 1,
            BorderColor = flat ? null : open ? theme.Get(GnomeTheme.Primary) : theme.Get(GnomeTheme.Border),
            BorderRadius = flat ? 8 : 10,
            Cursor = Cursor.Pointer,
            AccessibilityName = Props.AccessibilityName ?? current.Label,
            AccessibilityRole = AccessibilityRole.ComboBox,
            OnClick = Toggle,
            HoverStyle = flat
                ? new Style
                {
                    BackgroundColor = theme.Get(GnomeTheme.SurfaceRaised),
                }
                : new Style
                {
                    BorderColor = theme.Get(GnomeTheme.Primary),
                },
            FocusStyle = new Style
            {
                OutlineWidth = 2,
                OutlineColor = theme.Get(GnomeTheme.Primary),
                OutlineOffset = 1,
            },
            Children = children,
        };
    }

    private Portal BuildPopup(Theme theme)
    {
        var items = new List<Blob>();

        foreach (var option in Props.Options)
        {
            items.Add(BuildOption(theme, option));
        }

        return new Portal
        {
            Anchor = anchor,
            Placement = PortalPlacement.BottomStart,
            OnDismiss = _ => { open = false; },
            FocusScope = new FocusScopeOptions(modal: false),
            Width = Props.Width is { } width ? Length.Px(width) : 200,
            Padding = 6,
            Gap = 2,
            FlexDirection = FlexDirection.Column,
            BackgroundColor = theme.Get(GnomeTheme.SurfaceRaised),
            BorderWidth = 1,
            BorderColor = theme.Get(GnomeTheme.Border),
            BorderRadius = 10,
            BoxShadow = new BoxShadow
            {
                OffsetX = 0,
                OffsetY = 8,
                Blur = 24,
                Color = Color.Black.WithOpacity(0.35),
            },
            Children = items,
        };
    }

    private Button BuildOption(Theme theme, SelectOption option)
    {
        var selected = option.Value == Props.Value;
        var background = selected
            ? theme.Get(GnomeTheme.Primary).WithOpacity(0.14)
            : Color.Transparent;
        var hoverBackground = selected
            ? theme.Get(GnomeTheme.Primary).WithOpacity(0.2)
            : theme.Get(GnomeTheme.SurfaceRaised);
        var foreground = selected
            ? theme.Get(GnomeTheme.Primary)
            : theme.Get(GnomeTheme.Text);

        return new Button
        {
            Width = Length.Percent(100),
            Height = 34,
            FlexDirection = FlexDirection.Row,
            AlignItems = AlignItems.Center,
            JustifyContent = JustifyContent.Start,
            Padding = Edges.Horizontal(10),
            BackgroundColor = background,
            BorderRadius = 6,
            Cursor = Cursor.Pointer,
            AccessibilityName = option.Label,
            AccessibilityRole = AccessibilityRole.MenuItem,
            OnClick = () => Choose(option.Value),
            HoverStyle = new Style
            {
                BackgroundColor = hoverBackground,
            },
            Children =
            [
                new Text
                {
                    Content = option.Label,
                    FontSize = 14,
                    Color = foreground,
                },
            ],
        };
    }

    private void Toggle() => open = !open;

    private void Choose(string value)
    {
        open = false;
        Dispatch(Props.OnChange, value);
    }
}
