using Goo;

namespace Gnome.Views.Components.Common;

public sealed class Surface : View
{
    public Blob[] Children { get; init; } = [];
    public double Padding { get; init; }
    public double Radius { get; init; } = 12;
    public Color? Background { get; init; }
    public Color? Border { get; init; }
    public double BorderWidth { get; init; } = 1;
    public double? Flex { get; init; }
    public double? MinHeight { get; init; }
    public bool Clip { get; init; }

    protected override Blob Build()
    {
        var theme = Theme.Read()!;
        var padding = Padding;
        var radius = Radius;
        var borderWidth = BorderWidth;
        var minHeight = MinHeight is { } height ? Length.Px(height) : (Length?)null;

        return new Container
        {
            Flex = Flex,
            MinHeight = minHeight,
            Overflow = Clip ? Overflow.Hidden : null,
            Padding = padding,
            BorderRadius = radius,
            BackgroundColor = Background ?? theme.Get(GnomeTheme.Surface),
            BorderWidth = borderWidth,
            BorderColor = Border ?? theme.Get(GnomeTheme.Border),
            FlexDirection = FlexDirection.Column,
            Children = Children,
        };
    }
}
