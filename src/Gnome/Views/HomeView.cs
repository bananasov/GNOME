using Goo;
using Gnome.ViewModels;
using Gnome.Views.Components.Mods;

namespace Gnome.Views;

public sealed class HomeView : Cell
{
    public HomeViewModel ViewModel { get; init; } = default!;

    protected override Blob Build()
    {
        var vm = ViewModel;

        return new Column
        {
            Width = Length.Percent(100),
            Height = Length.Percent(100),
            Gap = 12,
            Children =
            [
                BuildToolbar(vm),
                BuildFilterBar(vm),
                Mount<ModTableProps, ModTable>(
                    new ModTableProps
                    {
                        Mods = vm.VisibleMods.Value,
                    },
                    "mods"),
            ],
        };
    }

    private static ModToolbar BuildToolbar(HomeViewModel vm)
    {
        return new ModToolbar
        {
            Query = vm.Query.Value,
            OnQueryChange = vm.SetQuery,
            SortDirection = vm.SortDirection.Value,
            OnSortDirectionChange = vm.SetSortDirection,
            SortField = vm.SortField.Value,
            OnSortFieldChange = vm.SetSortField,
        };
    }

    private static ModFilterBar BuildFilterBar(HomeViewModel vm)
    {
        return new ModFilterBar
        {
            TagWhitelist = vm.Category.Value,
            OnTagWhitelistChange = vm.SetCategory,
            TagBlacklist = vm.Tag.Value,
            OnTagBlacklistChange = vm.SetTag,
            Version = vm.Version.Value,
            OnVersionChange = vm.SetVersion,
        };
    }
}
