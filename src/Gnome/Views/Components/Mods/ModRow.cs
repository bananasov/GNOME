using Goo;
using Gnome.Models.Manifest;

namespace Gnome.Views.Components.Mods;

public sealed class ModRow : View
{
    public ModManifest Mod { get; init; } = default!;
    public int Index { get; init; }

    protected override Blob Build()
    {
        var theme = Theme.Read()!;

        return new Row
        {
            Width = Length.Percent(100),
            Height = 72,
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
                BuildIndex(theme),
                new ModThumbnail(),
                BuildNameColumn(theme),
                BuildAuthor(theme),
                BuildVersion(theme),
                new Container { Width = 100 },
            ],
        };
    }

    private Text BuildIndex(Theme theme)
    {
        return new Text
        {
            Content = (Index + 1).ToString(),
            Width = 32,
            FontSize = 13,
            Color = theme.Get(GnomeTheme.TextMuted),
        };
    }

    private Column BuildNameColumn(Theme theme)
    {
        return new Column
        {
            Flex = 1,
            MinWidth = 0,
            Gap = 2,
            JustifyContent = JustifyContent.Center,
            Children =
            [
                new Text
                {
                    Content = Mod.DisplayName,
                    FontSize = 14,
                    FontWeight = 600,
                    Color = theme.Get(GnomeTheme.Text),
                    TextWrap = TextWrap.NoWrap,
                    TextTrimming = TextTrimming.Ellipsis,
                },
                new Text
                {
                    Content = Mod.Description,
                    FontSize = 12,
                    Color = theme.Get(GnomeTheme.TextMuted),
                    TextWrap = TextWrap.NoWrap,
                    TextTrimming = TextTrimming.Ellipsis,
                },
            ],
        };
    }

    private Text BuildAuthor(Theme theme)
    {
        return new Text
        {
            Content = string.Join(", ", Mod.Authors),
            Width = 160,
            FontSize = 13,
            Color = theme.Get(GnomeTheme.TextMuted),
            TextWrap = TextWrap.NoWrap,
            TextTrimming = TextTrimming.Ellipsis,
        };
    }

    private Text BuildVersion(Theme theme)
    {
        return new Text
        {
            Content = "TODO",
            Width = 100,
            FontSize = 13,
            Color = theme.Get(GnomeTheme.TextMuted),
            TextWrap = TextWrap.NoWrap,
            TextTrimming = TextTrimming.Ellipsis,
        };
    }
}
