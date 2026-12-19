using Goo;
using Gnome.ViewModels;
using Gnome.Views.Components.Icons;
using Gnome.Views.Components.Inputs;

namespace Gnome.Views.Components.Mods;

public sealed class ModToolbar : View
{
    private static readonly SelectOption[] SortDirectionOptions =
    [
        new() { Value = nameof(ModSortDirection.Descending), Label = "Descending" },
        new() { Value = nameof(ModSortDirection.Ascending), Label = "Ascending" },
    ];

    private static readonly SelectOption[] SortFieldOptions =
    [
        new() { Value = nameof(ModSortField.Downloads), Label = "Downloads" },
        new() { Value = nameof(ModSortField.Name), Label = "Name" },
        new() { Value = nameof(ModSortField.Author), Label = "Author" },
        new() { Value = nameof(ModSortField.Version), Label = "Version" },
    ];

    public string Query { get; init; } = "";
    public Action<string> OnQueryChange { get; init; } = static _ => { };
    public ModSortDirection SortDirection { get; init; }
    public Action<ModSortDirection> OnSortDirectionChange { get; init; } = static _ => { };
    public ModSortField SortField { get; init; }
    public Action<ModSortField> OnSortFieldChange { get; init; } = static _ => { };

    protected override Blob Build()
    {
        return new Row
        {
            Width = Length.Percent(100),
            Gap = 10,
            AlignItems = AlignItems.Center,
            Children =
            [
                new SearchBox
                {
                    Value = Query,
                    OnChange = OnQueryChange,
                },
                Cell.Mount<SelectProps, Select>(
                    new SelectProps
                    {
                        Options = SortDirectionOptions,
                        Value = SortDirection.ToString(),
                        OnChange = value => OnSortDirectionChange(Enum.Parse<ModSortDirection>(value)),
                        LeadingIcon = LucideIcons.ArrowDownWideNarrow,
                        AccessibilityName = "Sort direction",
                        Width = 170,
                    },
                    "sort-direction"),
                Cell.Mount<SelectProps, Select>(
                    new SelectProps
                    {
                        Options = SortFieldOptions,
                        Value = SortField.ToString(),
                        OnChange = value => OnSortFieldChange(Enum.Parse<ModSortField>(value)),
                        LeadingIcon = LucideIcons.ArrowUpDown,
                        AccessibilityName = "Sort field",
                        Width = 170,
                    },
                    "sort-field"),
            ],
        };
    }
}
