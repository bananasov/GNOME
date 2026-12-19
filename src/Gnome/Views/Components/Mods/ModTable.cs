using Goo;
using Gnome.Views.Components.Common;
using Gnome.Models.Manifest;

namespace Gnome.Views.Components.Mods;

public sealed class ModTable : Cell<ModTableProps>
{
    private const double RowHeight = 72;

    protected override Blob Build()
    {
        var mods = Props.Mods;
        Element body = mods.Count == 0 ? BuildEmptyState() : BuildList(mods);

        return new Surface
        {
            Children =
            [
                new ModTableHeader(),
                body,
            ],
            Radius = 12,
            Flex = 1,
            MinHeight = 0,
            Clip = true,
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
                    Content = "No mods found",
                    FontSize = 14,
                    Color = theme.Get(GnomeTheme.TextMuted),
                },
            ],
        };
    }

    private static Virtual BuildList(IReadOnlyList<ModManifest> mods)
    {
        var list = Virtual.List(
            mods.Count,
            RowHeight,
            index => new ModRow
            {
                Mod = mods[index],
                Index = index,
            });

        list.FlexGrow = 1;
        list.MinHeight = 0;
        list.ScrollbarY = GnomeTheme.ListScrollbar;

        return list;
    }
}
