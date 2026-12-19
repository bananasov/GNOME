using Goo;

namespace Gnome.Views.Components.Mods;

public sealed class ModTableHeader : View
{
    protected override Blob Build()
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
                new Container { Width = 44 },
                BuildHeaderText("Name", null, theme, flex: 1),
                BuildHeaderText("Author", 160, theme),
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
}
