using Goo;
using Gnome.Models.BepInEx;
using Gnome.Models.Manifest;
using Gnome.Models.Profiles;

namespace Gnome.ViewModels;

public sealed class ProfileViewModel
{
    private IReadOnlyList<ModManifest> allMods;

    public State<IReadOnlyList<GameProfile>> Profiles { get; } = new([]);
    public State<string> ActiveProfileId { get; } = new("");
    public State<IReadOnlyList<ProfileMod>> InstalledMods { get; } = new([]);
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
    public State<IReadOnlyList<ProfileMod>> VisibleInstalledMods { get; }

    public ProfileViewModel(IReadOnlyList<ModManifest> mods)
    {
        allMods = mods;
        VisibleMods = new State<IReadOnlyList<ModManifest>>(Compute());
        VisibleInstalledMods = new State<IReadOnlyList<ProfileMod>>(ComputeInstalled());
    }

    public void SetProfiles(IReadOnlyList<GameProfile> value) => Profiles.Set(value);

    public void SetActiveProfile(string value) => ActiveProfileId.Set(value);

    public void SetInstalledMods(IReadOnlyList<ProfileMod> value)
    {
        InstalledMods.Set(value);
        Recompute();
    }

    public void SetManifests(IReadOnlyList<ModManifest> manifests)
    {
        allMods = manifests;
        Recompute();
    }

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

    private void Recompute()
    {
        VisibleMods.Set(Compute());
        VisibleInstalledMods.Set(ComputeInstalled());
    }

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

    private IReadOnlyList<ProfileMod> ComputeInstalled()
    {
        var items = ApplyInstalledFilters(InstalledMods.Value);
        items = ApplyInstalledSort(items);
        return [.. items];
    }

    private IEnumerable<ProfileMod> ApplyInstalledFilters(IEnumerable<ProfileMod> items)
    {
        var query = Query.Value.Trim();

        if (query.Length > 0)
        {
            items = items.Where(mod =>
                mod.DisplayName.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                mod.ModId.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                MatchesManifestQuery(FindManifest(mod.ModId), query));
        }

        if (Category.Value != "All Categories")
            items = items.Where(mod => HasTag(FindManifest(mod.ModId), Category.Value));

        if (Tag.Value != "All Tags")
            items = items.Where(mod => !HasTag(FindManifest(mod.ModId), Tag.Value));

        if (Version.Value != "All Versions")
            items = items.Where(mod => HasGameVersion(FindManifest(mod.ModId), Version.Value));

        return items;
    }

    private IEnumerable<ProfileMod> ApplyInstalledSort(IEnumerable<ProfileMod> items)
    {
        var sorted = SortField.Value switch
        {
            ModSortField.Downloads => items.OrderBy(mod => FindManifest(mod.ModId)?.DownloadCount ?? 0),
            ModSortField.Name => items.OrderBy(mod => mod.DisplayName, StringComparer.OrdinalIgnoreCase),
            ModSortField.Author => items.OrderBy(mod => GetFirstAuthor(FindManifest(mod.ModId)), StringComparer.OrdinalIgnoreCase),
            ModSortField.Version => items.OrderBy(mod => mod.Version, StringComparer.OrdinalIgnoreCase),
            _ => items,
        };

        return SortDirection.Value == ModSortDirection.Descending
            ? sorted.Reverse()
            : sorted;
    }

    private ModManifest? FindManifest(string modId)
    {
        for (var i = 0; i < allMods.Count; i++)
        {
            if (string.Equals(allMods[i].Id, modId, StringComparison.Ordinal))
                return allMods[i];
        }

        return null;
    }

    private static bool MatchesManifestQuery(ModManifest? manifest, string query)
    {
        if (manifest is null)
            return false;

        if (manifest.Description.Contains(query, StringComparison.OrdinalIgnoreCase))
            return true;

        for (var i = 0; i < manifest.Authors.Count; i++)
        {
            if (manifest.Authors[i].Contains(query, StringComparison.OrdinalIgnoreCase))
                return true;
        }

        return false;
    }

    private static bool HasTag(ModManifest? manifest, string tag)
    {
        if (manifest is null)
            return true;

        for (var i = 0; i < manifest.Tags.Count; i++)
        {
            if (string.Equals(manifest.Tags[i], tag, StringComparison.OrdinalIgnoreCase))
                return true;
        }

        return false;
    }

    private static bool HasGameVersion(ModManifest? manifest, string version)
    {
        if (manifest is null)
            return true;

        for (var i = 0; i < manifest.Artifacts.Count; i++)
        {
            if (string.Equals(manifest.Artifacts[i].GameVersion, version, StringComparison.OrdinalIgnoreCase))
                return true;
        }

        return false;
    }

    private static string GetFirstAuthor(ModManifest? manifest) =>
        manifest is not null && manifest.Authors.Count > 0 ? manifest.Authors[0] : "";
}
