using Goo;

namespace Gnome.Views.Components.Mods;

public sealed class ModThumbnail : View
{
    public bool? HasIcon { get; init; }

    protected override Blob Build()
    {
        var theme = Theme.Read()!;
        var borderColor = HasIcon == true
            ? theme.Get(GnomeTheme.Success)
            : theme.Get(GnomeTheme.Border);
        var borderWidth = HasIcon == true ? 2 : 1;

        return new Container
        {
            Width = 44,
            Height = 44,
            BackgroundColor = theme.Get(GnomeTheme.SurfaceRaised),
            BorderWidth = borderWidth,
            BorderColor = borderColor,
            BorderRadius = 10,
        };
    }
}
