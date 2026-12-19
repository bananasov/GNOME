using Goo;
using Gnome.Views.Components.Icons;

namespace Gnome.Views.Components.Inputs;

public sealed class SearchBox : View
{
    public string Value { get; init; } = "";
    public Action<string> OnChange { get; init; } = static _ => { };
    public string Placeholder { get; init; } = "Search Mods";

    protected override Blob Build()
    {
        var theme = Theme.Read()!;

        return new Row
        {
            Flex = 1,
            MinWidth = 0,
            Height = 38,
            AlignItems = AlignItems.Center,
            Gap = 8,
            Padding = Edges.Horizontal(12),
            BackgroundColor = theme.Get(GnomeTheme.Surface),
            BorderWidth = 1,
            BorderColor = theme.Get(GnomeTheme.Border),
            BorderRadius = 10,
            Children =
            [
                new Icon
                {
                    Source = LucideIcons.Search,
                    Size = 16,
                    Color = theme.Get(GnomeTheme.TextMuted),
                },
                BuildEntry(theme),
            ],
        };
    }

    private TextEntry BuildEntry(Theme theme)
    {
        return new TextEntry
        {
            Value = Value,
            OnChange = OnChange,
            Placeholder = Placeholder,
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
        };
    }
}
