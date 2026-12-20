using Goo;
using Gnome.Models.BepInEx;
using Gnome.Models.Manifest;
using Gnome.Models.Profiles;

namespace Gnome.ViewModels;

public sealed class ProfileViewModel
{
    private readonly IReadOnlyList<ModManifest> allMods;

    public State<IReadOnlyList<GameProfile>> Profiles { get; } = new([]);
    public State<string> ActiveProfileId { get; } = new("");
    public State<BepInExInstallation?> BepInEx { get; } = new(null);
    public State<bool> IsBusy { get; } = new(false);
    public State<string?> Error { get; } = new(null);
    public State<string> Query { get; } = new("");
    public State<ModSortField> SortField { get; } = new(ModSortField.Downloads);
    public State<ModSortDirection> SortDirection { get; } = new(ModSortDirection.Descending);
    public State<string> Category { get; } = new("All Categories");
    public State<string> Tag { get; } = new("All Tags");
    public State<string> Version { get; } = new("0.35.1");
    public State<IReadOnlyList<ModManifest>> VisibleMods { get; }

    public ProfileViewModel(IReadOnlyList<ModManifest> mods)
    {
        allMods = mods;
        VisibleMods = new State<IReadOnlyList<ModManifest>>(Compute());
    }

    public void SetProfiles(IReadOnlyList<GameProfile> value) => Profiles.Set(value);

    public void SetActiveProfile(string value) => ActiveProfileId.Set(value);

    public void SetBepInEx(BepInExInstallation? value) => BepInEx.Set(value);

    public void SetBusy(bool value) => IsBusy.Set(value);

    public void SetError(string? value) => Error.Set(value);

    public void SetQuery(string value)
    {
        Query.Set(value);
        Recompute();
    }

    public void SetSortField(ModSortField value)
    {
        SortField.Set(value);
        Recompute();
    }

    public void SetSortDirection(ModSortDirection value)
    {
        SortDirection.Set(value);
        Recompute();
    }

    public void SetCategory(string value)
    {
        Category.Set(value);
        Recompute();
    }

    public void SetTag(string value)
    {
        Tag.Set(value);
        Recompute();
    }

    public void SetVersion(string value)
    {
        Version.Set(value);
        Recompute();
    }

    private void Recompute() => VisibleMods.Set(Compute());

    private IReadOnlyList<ModManifest> Compute()
    {
        var items = ApplyFilters(allMods);
        items = ApplySort(items);
        return [.. items];
    }

    private IEnumerable<ModManifest> ApplyFilters(IEnumerable<ModManifest> items)
    {
        // var query = Query.Value.Trim();
        // if (query.Length > 0)
        // {
        //     items = items.Where(mod =>
        //         mod.DisplayName.Contains(query, StringComparison.OrdinalIgnoreCase) ||
        //         mod.Description.Contains(query, StringComparison.OrdinalIgnoreCase) ||
        //         mod.Author.Contains(query, StringComparison.OrdinalIgnoreCase));
        // }

        // if (Category.Value != "All Categories")
        //     items = items.Where(mod => mod.Category == Category.Value);

        // if (Tag.Value != "All Tags")
        //     items = items.Where(mod => mod.Tag == Tag.Value);

        // if (Version.Value != "All Versions")
        //     items = items.Where(mod => mod.GameVersion == Version.Value);

        return items;
    }

    private IEnumerable<ModManifest> ApplySort(IEnumerable<ModManifest> items)
    {
        var sorted = SortField.Value switch
        {
            ModSortField.Downloads => items.OrderBy(mod => mod.DownloadCount),
            ModSortField.Name => items.OrderBy(mod => mod.DisplayName, StringComparer.OrdinalIgnoreCase),
            // TODO: Implement
            // ModSortField.Author => items.OrderBy(mod => mod.Author, StringComparer.OrdinalIgnoreCase),
            // ModSortField.Version => items.OrderBy(mod => mod.Version, StringComparer.OrdinalIgnoreCase),
            _ => items,
        };

        return SortDirection.Value == ModSortDirection.Descending
            ? sorted.Reverse()
            : sorted;
    }
}
