namespace Gnome.Views.Components.Inputs;

public readonly record struct SelectOption
{
    public string Value { get; init; }
    public string Label { get; init; }
}
