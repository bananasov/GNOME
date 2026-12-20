using Goo;
using Gnome.Models.Profiles;
using Gnome.Views.Components.Common;

namespace Gnome.Views.Components.Profiles;

public sealed class InstalledModTable : Cell<InstalledModTableProps>
{
    private const double RowHeight = 56;

    protected override Blob Build()
    {
        var mods = Props.Mods;
        Element body = mods.Count == 0 ? BuildEmptyState() : BuildList(mods);

        return new Surface
        {
            Children =
            [
                BuildHeader(),
                body,
            ],
            Radius = 12,
            Flex = 1,
            MinHeight = 0,
            Clip = true,
        };
    }

    private static Row BuildHeader()
    {
        var theme = Theme.Read()!;

        return new Row
        {
            Width = Length.Percent(100),
            Height = 40,
            Padding = Edges.Horizontal(16),
            Gap = 12,
            AlignItems = AlignItems.Center,
            BackgroundColor = theme.Get(GnomeTheme.SurfaceRaised).WithOpacity(0.4),
            BorderWidth = Edges.Only(bottom: 1),
            BorderColor = theme.Get(GnomeTheme.Border),
            Children =
            [
                BuildHeaderText("#", 32, theme),
                BuildHeaderText("Name", null, theme, flex: 1),
                BuildHeaderText("Version", 100, theme),
                BuildHeaderText("Actions", 100, theme, alignRight: true),
            ],
        };
    }

    private static Text BuildHeaderText(
        string text,
        double? width,
        Theme theme,
        double? flex = null,
        bool alignRight = false)
    {
        return new Text
        {
            Content = text,
            Width = width is { } w ? Length.Px(w) : null,
            Flex = flex,
            MinWidth = flex is not null ? Length.Px(0) : null,
            FontSize = 12,
            FontWeight = 600,
            Color = theme.Get(GnomeTheme.TextMuted),
            TextAlign = alignRight ? TextAlign.Right : TextAlign.Left,
            TextWrap = TextWrap.NoWrap,
            TextTrimming = TextTrimming.Ellipsis,
        };
    }

    private static Container BuildEmptyState()
    {
        var theme = Theme.Read()!;

        return new Container
        {
            Flex = 1,
            AlignItems = AlignItems.Center,
            JustifyContent = JustifyContent.Center,
            Children =
            [
                new Text
                {
                    Content = "No mods installed",
                    FontSize = 14,
                    Color = theme.Get(GnomeTheme.TextMuted),
                },
            ],
        };
    }

    private Virtual BuildList(IReadOnlyList<ProfileMod> mods)
    {
        var list = Virtual.List(
            mods.Count,
            RowHeight,
            index => new InstalledModRow
            {
                Mod = mods[index],
                Index = index,
                OnUninstall = Props.OnUninstall,
                OnSetEnabled = Props.OnSetEnabled,
            });

        list.FlexGrow = 1;
        list.MinHeight = 0;
        list.ScrollbarY = GnomeTheme.ListScrollbar;

        return list;
    }
}
