using Goo;
using Gnome.Views.Components.Icons;
using Gnome.Views.Components.Inputs;

namespace Gnome.Views.Components.Mods;

public sealed class ModFilterBar : View
{
    private static readonly SelectOption[] DefaultCategoryOptions =
    [
        new() { Value = "All Categories", Label = "All Categories" },
        new() { Value = "QoL", Label = "QoL" },
        new() { Value = "Graphics", Label = "Graphics" },
        new() { Value = "UI", Label = "UI" },
        new() { Value = "Audio", Label = "Audio" },
        new() { Value = "Performance", Label = "Performance" },
    ];

    private static readonly SelectOption[] DefaultTagOptions =
    [
        new() { Value = "All Tags", Label = "All Tags" },
        new() { Value = "QoL", Label = "QoL" },
        new() { Value = "Cosmetic", Label = "Cosmetic" },
        new() { Value = "Cheats", Label = "Cheats" },
        new() { Value = "Framework", Label = "Framework" },
    ];

    private static readonly SelectOption[] DefaultVersionOptions =
    [
        new() { Value = "0.35.1", Label = "0.35.1" },
        new() { Value = "0.35.0", Label = "0.35.0" },
        new() { Value = "0.34.2", Label = "0.34.2" },
        new() { Value = "All Versions", Label = "All Versions" },
    ];

    public IReadOnlyList<SelectOption> CategoryOptions { get; init; } = DefaultCategoryOptions;
    public IReadOnlyList<SelectOption> TagOptions { get; init; } = DefaultTagOptions;
    public IReadOnlyList<SelectOption> VersionOptions { get; init; } = DefaultVersionOptions;

    public string Category { get; init; } = "All Categories";
    public Action<string> OnCategoryChange { get; init; } = static _ => { };

    public string Tag { get; init; } = "All Tags";
    public Action<string> OnTagChange { get; init; } = static _ => { };

    public string Version { get; init; } = "0.35.1";
    public Action<string> OnVersionChange { get; init; } = static _ => { };

    protected override Blob Build()
    {
        return new Row
        {
            Width = Length.Percent(100),
            Gap = 10,
            AlignItems = AlignItems.Center,
            Children =
            [
                Cell.Mount<SelectProps, Select>(
                    new SelectProps
                    {
                        Options = CategoryOptions,
                        Value = Category,
                        OnChange = OnCategoryChange,
                        LeadingIcon = LucideIcons.Filter,
                        AccessibilityName = "Category filter",
                        Flex = 1,
                    },
                    "category"),
                Cell.Mount<SelectProps, Select>(
                    new SelectProps
                    {
                        Options = TagOptions,
                        Value = Tag,
                        OnChange = OnTagChange,
                        LeadingIcon = LucideIcons.FilterX,
                        AccessibilityName = "Tag filter",
                        Flex = 1,
                    },
                    "tag"),
                Cell.Mount<SelectProps, Select>(
                    new SelectProps
                    {
                        Options = VersionOptions,
                        Value = Version,
                        OnChange = OnVersionChange,
                        LeadingIcon = LucideIcons.Filter,
                        AccessibilityName = "Game version filter",
                        Width = 170,
                    },
                    "version"),
            ],
        };
    }
}
