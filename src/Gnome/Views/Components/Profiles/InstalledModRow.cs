using Goo;
using Gnome.Models.Profiles;
using Gnome.Views.Components.Common;
using Gnome.Views.Components.Icons;

namespace Gnome.Views.Components.Profiles;

public sealed class InstalledModRow : View
{
    public ProfileMod Mod { get; init; } = default!;
    public int Index { get; init; }
    public Action<string> OnUninstall { get; init; } = static _ => { };
    public Action<string, bool> OnSetEnabled { get; init; } = static (_, _) => { };

    protected override Blob Build()
    {
        var theme = Theme.Read()!;

        return new Row
        {
            Width = Length.Percent(100),
            Height = 56,
            Padding = Edges.Horizontal(16),
            Gap = 12,
            AlignItems = AlignItems.Center,
            BackgroundColor = Color.Transparent,
            BorderWidth = Edges.Only(bottom: 1),
            BorderColor = theme.Get(GnomeTheme.Border),
            HoverStyle = new Style
            {
                BackgroundColor = theme.Get(GnomeTheme.SurfaceRaised).WithOpacity(0.5),
            },
            Children =
            [
                new Text
                {
                    Content = (Index + 1).ToString(),
                    Width = 32,
                    FontSize = 13,
                    Color = theme.Get(GnomeTheme.TextMuted),
                },
                new Text
                {
                    Content = Mod.DisplayName,
                    Flex = 1,
                    MinWidth = 0,
                    FontSize = 14,
                    FontWeight = 600,
                    Color = theme.Get(GnomeTheme.Text),
                    TextWrap = TextWrap.NoWrap,
                    TextTrimming = TextTrimming.Ellipsis,
                },
                new Text
                {
                    Content = Mod.Version,
                    Width = 100,
                    FontSize = 13,
                    Color = theme.Get(GnomeTheme.TextMuted),
                    TextWrap = TextWrap.NoWrap,
                    TextTrimming = TextTrimming.Ellipsis,
                },
                new Container
                {
                    Width = 100,
                    FlexDirection = FlexDirection.Row,
                    AlignItems = AlignItems.Center,
                    JustifyContent = JustifyContent.End,
                    Gap = 8,
                    Children =
                    [
                        new ToggleSwitch
                        {
                            Value = Mod.Enabled,
                            TrackWidth = 32,
                            TrackHeight = 18,
                            ThumbSize = 14,
                            AccessibilityName = $"Enable {Mod.DisplayName}",
                            OnChange = enabled => OnSetEnabled(Mod.ModId, enabled),
                        },
                        new IconButton
                        {
                            Source = LucideIcons.Trash,
                            AccessibilityName = $"Uninstall {Mod.DisplayName}",
                            Danger = true,
                            OnClick = () => OnUninstall(Mod.ModId),
                        },
                    ],
                },
            ],
        };
    }
}
