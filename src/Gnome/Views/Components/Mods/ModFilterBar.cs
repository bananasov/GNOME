using Goo;
using Gnome.Views.Components.Icons;
using Gnome.Views.Components.Inputs;

namespace Gnome.Views.Components.Mods;

public sealed class ModFilterBar : View
{
    private static readonly SelectOption[] DefaultTagWhitelistOptions =
    [
        new() { Value = "All Tags", Label = "All Tags" },
        new() { Value = "QoL", Label = "QoL" },
        new() { Value = "Graphics", Label = "Graphics" },
        new() { Value = "UI", Label = "UI" },
        new() { Value = "Audio", Label = "Audio" },
        new() { Value = "Performance", Label = "Performance" },
    ];

    private static readonly SelectOption[] DefaultTagBlacklistOptions =
    [
        new() { Value = "No Exclusions", Label = "No Exclusions" },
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

    public IReadOnlyList<SelectOption> TagWhitelistOptions { get; init; } = DefaultTagWhitelistOptions;
    public IReadOnlyList<SelectOption> TagBlacklistOptions { get; init; } = DefaultTagBlacklistOptions;
    public IReadOnlyList<SelectOption> VersionOptions { get; init; } = DefaultVersionOptions;

    public string TagWhitelist { get; init; } = "All Tags";
    public Action<string> OnTagWhitelistChange { get; init; } = static _ => { };

    public string TagBlacklist { get; init; } = "No Exclusions";
    public Action<string> OnTagBlacklistChange { get; init; } = static _ => { };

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
                        Options = TagWhitelistOptions,
                        Value = TagWhitelist,
                        OnChange = OnTagWhitelistChange,
                        LeadingIcon = LucideIcons.Filter,
                        AccessibilityName = "Tag whitelist",
                        Flex = 1,
                    },
                    "tag-whitelist"),
                Cell.Mount<SelectProps, Select>(
                    new SelectProps
                    {
                        Options = TagBlacklistOptions,
                        Value = TagBlacklist,
                        OnChange = OnTagBlacklistChange,
                        LeadingIcon = LucideIcons.FilterX,
                        AccessibilityName = "Tag blacklist",
                        Flex = 1,
                    },
                    "tag-blacklist"),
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
