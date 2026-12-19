using Goo;
using Gnome.Models.Manifest;
using Gnome.Services;
using Gnome.ViewModels;
using Gnome.Views.Components;
using Gnome.Views.Components.Inputs;
using Gnome.Views.Components.Mods;

namespace Gnome.Views;

public sealed class DiscoveryView : Cell
{

    public DiscoveryViewModel ViewModel { get; init; } = default!;
    public IModManifestService ManifestService { get; init; } = default!;

    protected override void Mounted()
    {
        if (!ViewModel.HasLoaded && !ViewModel.IsLoading.Value)
            StartLoad();
    }

    private void StartLoad()
    {
        Run(async token =>
        {
            ViewModel.SetLoading(true);
            ViewModel.SetError(null);

            try
            {
                var manifests = await ManifestService.GetManifestsAsync(token);
                if (token.IsCancellationRequested)
                    return;

                ViewModel.SetManifests(manifests);
            }
            catch (OperationCanceledException)
            {
            }
            catch (Exception ex)
            {
                ViewModel.SetError(ex.Message);
            }
            finally
            {
                ViewModel.SetLoading(false);
            }
        }, latest: "load-manifests");
    }

    protected override Blob Build()
    {
        var vm = ViewModel;
        var isLoading = vm.IsLoading.Value;
        var error = vm.Error.Value;
        var mods = vm.VisibleMods.Value;

        return new Column
        {
            Width = Length.Percent(100),
            Height = Length.Percent(100),
            Gap = 12,
            Children =
            [
                BuildToolbar(vm),
                BuildFilterBar(vm),
                BuildBody(vm, isLoading, error, mods),
            ],
        };
    }

    private static ModToolbar BuildToolbar(DiscoveryViewModel vm)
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

    private static ModFilterBar BuildFilterBar(DiscoveryViewModel vm)
    {
        return new ModFilterBar
        {
            TagWhitelist = vm.TagWhitelist.Value,
            OnTagWhitelistChange = vm.SetTagWhitelist,
            TagWhitelistOptions = ToOptions(vm.TagWhitelistOptions.Value),
            TagBlacklist = vm.TagBlacklist.Value,
            OnTagBlacklistChange = vm.SetTagBlacklist,
            TagBlacklistOptions = ToOptions(vm.TagBlacklistOptions.Value),
            Version = vm.Version.Value,
            OnVersionChange = vm.SetVersion,
            VersionOptions = ToOptions(vm.VersionOptions.Value),
        };
    }

    private static SelectOption[] ToOptions(IReadOnlyList<string> values) =>
        [.. values.Select(value => new SelectOption { Value = value, Label = value })];

    private Element BuildBody(
        DiscoveryViewModel vm,
        bool isLoading,
        string? error,
        IReadOnlyList<ModManifest> mods)
    {
        if (isLoading)
            return BuildMessage("Loading mods...");

        if (error is not null)
            return BuildError(error);

        if (mods.Count == 0)
            return BuildMessage("No mods found");

        return BuildList(mods);
    }

    private static Container BuildMessage(string text)
    {
        var theme = Theme.Read()!;

        return new Container
        {
            Flex = 1,
            AlignItems = AlignItems.Center,
            JustifyContent = JustifyContent.Center,
            Children =
            [
                new Text
                {
                    Content = text,
                    FontSize = 14,
                    Color = theme.Get(GnomeTheme.TextMuted),
                },
            ],
        };
    }

    private Container BuildError(string message)
    {
        var theme = Theme.Read()!;

        return new Container
        {
            Flex = 1,
            AlignItems = AlignItems.Center,
            JustifyContent = JustifyContent.Center,
            Gap = 12,
            Children =
            [
                new Text
                {
                    Content = message,
                    FontSize = 14,
                    Color = theme.Get(GnomeTheme.Danger),
                },
                new Button
                {
                    Height = 34,
                    Padding = Edges.Horizontal(14),
                    BorderRadius = 8,
                    BackgroundColor = theme.Get(GnomeTheme.SurfaceRaised),
                    Cursor = Cursor.Pointer,
                    OnClick = StartLoad,
                    Children =
                    [
                        new Text
                        {
                            Content = "Retry",
                            FontSize = 14,
                            Color = theme.Get(GnomeTheme.Text),
                        },
                    ],
                },
            ],
        };
    }

    private static Container BuildList(IReadOnlyList<ModManifest> mods)
    {
        var children = new List<Blob>(mods.Count);
        for (var i = 0; i < mods.Count; i++)
            children.Add(new ModCard { Mod = mods[i] });

        return new Container
        {
            Flex = 1,
            MinHeight = 0,
            OverflowY = Overflow.Scroll,
            ScrollbarY = GnomeTheme.ListScrollbar,
            Layout = new Grid([GridTrack.Fr(1, 0, null), GridTrack.Fr(1, 0, null)]),
            ColumnGap = 12,
            RowGap = 12,
            Children = children,
        };
    }
}
