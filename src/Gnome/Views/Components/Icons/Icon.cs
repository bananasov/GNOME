using Goo;

namespace Gnome.Views.Components.Icons;

public sealed class Icon : View
{
    public SvgSource Source { get; init; } = LucideIcons.X;
    public double Size { get; init; } = 18;
    public Color? Color { get; init; }

    protected override Blob Build()
    {
        var svg = new Svg
        {
            Source = Source,
            Width = Size,
            Height = Size,
            MinWidth = Size,
            MinHeight = Size,
            Fit = ContentFit.Contain,
            FlexShrink = 0,
            AlignSelf = AlignSelf.Center,
        };

        if (Color is { } color)
            svg.Color = color;

        return svg;
    }

    protected override bool ShouldRebuild(View previous) =>
        previous is not Icon icon ||
        !ReferenceEquals(icon.Source, Source) ||
        icon.Size != Size ||
        icon.Color != Color;
}
