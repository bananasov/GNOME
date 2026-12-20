using Goo;

namespace Gnome.Views.Components.Inputs;

public readonly record struct SelectProps
{
    public SelectProps()
    {
    }

    public IReadOnlyList<SelectOption> Options { get; init; } = [];
    public string Value { get; init; } = "";
    public Action<string> OnChange { get; init; } = static _ => { };
    public SvgSource? LeadingIcon { get; init; }
    public string? AccessibilityName { get; init; }
    public double? Width { get; init; }
    public double? Flex { get; init; }
    public bool Flat { get; init; }
}
