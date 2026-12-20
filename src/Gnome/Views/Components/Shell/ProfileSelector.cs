using Goo;
using Gnome.Models.Profiles;
using Gnome.Views.Components.Common;
using Gnome.Views.Components.Icons;

namespace Gnome.Views.Components.Shell;

public sealed class ProfileSelector : Cell<ProfileSelectorProps>
{
    private readonly ElementHandle anchor = new();
    private readonly State<bool> open = new(false);
    private readonly State<bool> promptOpen = new(false);
    private readonly State<string> name = new("");

    protected override Blob Build()
    {
        var theme = Theme.Read()!;
        var children = new List<Blob>
        {
            BuildTrigger(theme),
        };

        if (open.Value)
            children.Add(BuildDropdown(theme));

        if (promptOpen.Value)
            children.Add(BuildPrompt(theme));

        return new Container
        {
            FlexDirection = FlexDirection.Column,
            Children = children,
        };
    }

    private Button BuildTrigger(Theme theme)
    {
        return new Button
        {
            Handle = anchor,
            Width = 180,
            Height = 36,
            FlexDirection = FlexDirection.Row,
            AlignItems = AlignItems.Center,
            Gap = 8,
            Padding = Edges.Horizontal(10),
            BackgroundColor = Color.Transparent,
            BorderWidth = 0,
            BorderRadius = 8,
            Cursor = Cursor.Pointer,
            AccessibilityName = "Profile",
            AccessibilityRole = AccessibilityRole.ComboBox,
            OnClick = Toggle,
            HoverStyle = new Style
            {
                BackgroundColor = theme.Get(GnomeTheme.SurfaceRaised),
            },
            FocusStyle = new Style
            {
                OutlineWidth = 2,
                OutlineColor = theme.Get(GnomeTheme.Primary),
                OutlineOffset = 1,
            },
            Children =
            [
                new Text
                {
                    Content = ResolveActiveProfileName(),
                    Flex = 1,
                    MinWidth = 0,
                    FontSize = 14,
                    Color = theme.Get(GnomeTheme.Text),
                    TextWrap = TextWrap.NoWrap,
                    TextTrimming = TextTrimming.Ellipsis,
                },
                new Icon
                {
                    Source = LucideIcons.ChevronDown,
                    Size = 16,
                    Color = theme.Get(GnomeTheme.TextMuted),
                },
            ],
        };
    }

    private Portal BuildDropdown(Theme theme)
    {
        var items = new List<Blob>();

        for (var i = 0; i < Props.Profiles.Count; i++)
            items.Add(BuildOption(theme, Props.Profiles[i]));

        if (Props.Profiles.Count > 0)
        {
            items.Add(new Container
            {
                Height = 1,
                Margin = Edges.Vertical(4),
                BackgroundColor = theme.Get(GnomeTheme.Border),
            });
        }

        items.Add(BuildNewProfileItem(theme));

        return new Portal
        {
            Anchor = anchor,
            Placement = PortalPlacement.BottomStart,
            OnDismiss = _ => open.Set(false),
            FocusScope = new FocusScopeOptions(modal: false),
            Width = 200,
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

    private Row BuildOption(Theme theme, GameProfile profile)
    {
        var selected = string.Equals(profile.Id, Props.ActiveProfileId, StringComparison.Ordinal);
        var background = selected
            ? theme.Get(GnomeTheme.Primary).WithOpacity(0.14)
            : Color.Transparent;
        var hoverBackground = selected
            ? theme.Get(GnomeTheme.Primary).WithOpacity(0.2)
            : theme.Get(GnomeTheme.SurfaceRaised);
        var foreground = selected
            ? theme.Get(GnomeTheme.Primary)
            : theme.Get(GnomeTheme.Text);

        return new Row
        {
            Width = Length.Percent(100),
            Height = 34,
            AlignItems = AlignItems.Center,
            BackgroundColor = background,
            BorderRadius = 6,
            Children =
            [
                new Button
                {
                    Flex = 1,
                    MinWidth = 0,
                    Height = 34,
                    FlexDirection = FlexDirection.Row,
                    AlignItems = AlignItems.Center,
                    JustifyContent = JustifyContent.Start,
                    Padding = Edges.Only(left: 10, right: 4),
                    BackgroundColor = Color.Transparent,
                    BorderRadius = 6,
                    Cursor = Cursor.Pointer,
                    AccessibilityName = profile.Name,
                    AccessibilityRole = AccessibilityRole.MenuItem,
                    OnClick = () => ChooseProfile(profile.Id),
                    HoverStyle = new Style
                    {
                        BackgroundColor = hoverBackground,
                    },
                    Children =
                    [
                        new Text
                        {
                            Content = profile.Name,
                            Flex = 1,
                            MinWidth = 0,
                            FontSize = 14,
                            Color = foreground,
                            TextWrap = TextWrap.NoWrap,
                            TextTrimming = TextTrimming.Ellipsis,
                        },
                    ],
                },
                new IconButton
                {
                    Source = LucideIcons.Trash,
                    AccessibilityName = $"Delete {profile.Name}",
                    Danger = true,
                    Size = 28,
                    IconSize = 14,
                    OnClick = () => DeleteProfile(profile.Id),
                },
            ],
        };
    }

    private Button BuildNewProfileItem(Theme theme)
    {
        return new Button
        {
            Width = Length.Percent(100),
            Height = 34,
            FlexDirection = FlexDirection.Row,
            AlignItems = AlignItems.Center,
            JustifyContent = JustifyContent.Start,
            Gap = 8,
            Padding = Edges.Horizontal(10),
            BackgroundColor = Color.Transparent,
            BorderRadius = 6,
            Cursor = Cursor.Pointer,
            AccessibilityName = "New profile",
            AccessibilityRole = AccessibilityRole.MenuItem,
            OnClick = OpenPrompt,
            HoverStyle = new Style
            {
                BackgroundColor = theme.Get(GnomeTheme.SurfaceRaised),
            },
            Children =
            [
                new Icon
                {
                    Source = LucideIcons.Plus,
                    Size = 14,
                    Color = theme.Get(GnomeTheme.TextMuted),
                },
                new Text
                {
                    Content = "New profile",
                    FontSize = 14,
                    Color = theme.Get(GnomeTheme.Text),
                },
            ],
        };
    }

    private Portal BuildPrompt(Theme theme)
    {
        return new Portal
        {
            Anchor = anchor,
            Placement = PortalPlacement.BottomStart,
            OnDismiss = _ => promptOpen.Set(false),
            FocusScope = new FocusScopeOptions(modal: false),
            Width = 260,
            Padding = 12,
            Gap = 8,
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
            Children =
            [
                new Text
                {
                    Content = "New profile",
                    FontSize = 14,
                    FontWeight = 600,
                    Color = theme.Get(GnomeTheme.Text),
                },
                new Row
                {
                    Height = 38,
                    AlignItems = AlignItems.Center,
                    Padding = Edges.Horizontal(10),
                    BackgroundColor = theme.Get(GnomeTheme.Surface),
                    BorderWidth = 1,
                    BorderColor = theme.Get(GnomeTheme.Border),
                    BorderRadius = 8,
                    Children =
                    [
                        new TextEntry
                        {
                            Value = name.Value,
                            OnChange = value => name.Set(value),
                            Placeholder = "Profile name",
                            Flex = 1,
                            MinWidth = 0,
                            Height = 36,
                            BackgroundColor = Color.Transparent,
                            BorderWidth = 0,
                            Padding = 0,
                            FontSize = 14,
                            Color = theme.Get(GnomeTheme.Text),
                            PlaceholderColor = theme.Get(GnomeTheme.TextMuted),
                            CaretColor = theme.Get(GnomeTheme.Primary),
                            SelectionColor = theme.Get(GnomeTheme.Primary).WithOpacity(0.3),
                            FocusStyle = new Style
                            {
                                OutlineWidth = 0,
                            },
                        },
                    ],
                },
                new Row
                {
                    Gap = 8,
                    JustifyContent = JustifyContent.End,
                    Children =
                    [
                        new Button
                        {
                            Height = 32,
                            Padding = Edges.Horizontal(12),
                            BorderRadius = 8,
                            BackgroundColor = Color.Transparent,
                            Cursor = Cursor.Pointer,
                            OnClick = ClosePrompt,
                            Children =
                            [
                                new Text
                                {
                                    Content = "Cancel",
                                    FontSize = 13,
                                    Color = theme.Get(GnomeTheme.TextMuted),
                                },
                            ],
                        },
                        new Button
                        {
                            Height = 32,
                            Padding = Edges.Horizontal(12),
                            BorderRadius = 8,
                            BackgroundColor = theme.Get(GnomeTheme.Primary),
                            Cursor = Cursor.Pointer,
                            OnClick = Create,
                            Children =
                            [
                                new Text
                                {
                                    Content = "Create",
                                    FontSize = 13,
                                    FontWeight = 600,
                                    Color = theme.Get(GnomeTheme.Background),
                                },
                            ],
                        },
                    ],
                },
            ],
        };
    }

    private string ResolveActiveProfileName()
    {
        if (string.IsNullOrWhiteSpace(Props.ActiveProfileId))
            return Props.Profiles.Count == 0 ? "No profile" : Props.Profiles[0].Name;

        for (var i = 0; i < Props.Profiles.Count; i++)
        {
            if (string.Equals(Props.Profiles[i].Id, Props.ActiveProfileId, StringComparison.Ordinal))
                return Props.Profiles[i].Name;
        }

        return Props.ActiveProfileId;
    }

    private void Toggle()
    {
        promptOpen.Set(false);
        open.Set(!open.Value);
    }

    private void ChooseProfile(string profileId)
    {
        open.Set(false);
        Props.OnProfileChange(profileId);
    }

    private void DeleteProfile(string profileId)
    {
        open.Set(false);
        Props.OnDelete(profileId);
    }

    private void OpenPrompt()
    {
        open.Set(false);
        name.Set("");
        promptOpen.Set(true);
    }

    private void ClosePrompt() => promptOpen.Set(false);

    private void Create()
    {
        var value = name.Value.Trim();

        if (value.Length == 0)
            return;

        promptOpen.Set(false);
        name.Set("");
        Props.OnCreate(value);
    }
}
