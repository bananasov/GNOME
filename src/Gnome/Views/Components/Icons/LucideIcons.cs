using Goo;

namespace Gnome.Views.Components.Icons;

public static class LucideIcons
{
    public static readonly SvgSource Play = LoadFromResource("play");
    public static readonly SvgSource CircleUser = LoadFromResource("circle-user");
    public static readonly SvgSource Search = LoadFromResource("search");
    public static readonly SvgSource Settings = LoadFromResource("settings");
    public static readonly SvgSource ChevronDown = LoadFromResource("chevron-down");
    public static readonly SvgSource ArrowDownWideNarrow = LoadFromResource("arrow-down-wide-narrow");
    public static readonly SvgSource ArrowUpDown = LoadFromResource("arrow-up-down");
    public static readonly SvgSource Filter = LoadFromResource("filter");
    public static readonly SvgSource FilterX = LoadFromResource("filter-x");
    public static readonly SvgSource Minus = LoadFromResource("minus");
    public static readonly SvgSource Square = LoadFromResource("square");
    public static readonly SvgSource Copy = LoadFromResource("copy");
    public static readonly SvgSource X = LoadFromResource("x");
    public static readonly SvgSource Download = LoadFromResource("download");
    public static readonly SvgSource Plus = LoadFromResource("plus");
    public static readonly SvgSource Trash = LoadFromResource("trash");

    private static SvgSource LoadFromResource(string name)
    {
        var assembly = typeof(LucideIcons).Assembly;
        var resourceName = $"Gnome.Assets.Icons.{name}.svg";
        using var stream = assembly.GetManifestResourceStream(resourceName)
            ?? throw new InvalidOperationException($"Embedded icon '{resourceName}' was not found.");

        return SvgSource.Load(stream);
    }
}
