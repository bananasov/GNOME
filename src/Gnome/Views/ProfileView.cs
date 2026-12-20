using Goo;
using Gnome.ViewModels;
using Gnome.Views.Components;
using Gnome.Views.Components.BepInEx;
using Gnome.Views.Components.Mods;

namespace Gnome.Views;

public sealed class ProfileView : Cell
{
    public ProfileViewModel ViewModel { get; init; } = default!;

    protected override Blob Build()
    {
        var theme = Theme.Read()!;
        var vm = ViewModel;
        var children = new List<Blob>();

        if (vm.BepInEx.Value is null)
        {
            children.Add(new BepInExStatusCard
            {
                BepInEx = null,
            });
        }

        if (vm.Error.Value is { } error)
        {
            children.Add(new Text
            {
                Content = error,
                FontSize = 13,
                Color = theme.Get(GnomeTheme.Danger),
            });
        }

        children.Add(BuildToolbar(vm));
        children.Add(BuildFilterBar(vm));
        children.Add(Mount<ModTableProps, ModTable>(
            new ModTableProps
            {
                Mods = vm.VisibleMods.Value,
            },
            "mods"));

        return new Column
        {
            Width = Length.Percent(100),
            Height = Length.Percent(100),
            Gap = 12,
            Children = children,
        };
    }

    private static ModToolbar BuildToolbar(ProfileViewModel vm)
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

    private static ModFilterBar BuildFilterBar(ProfileViewModel vm)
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
