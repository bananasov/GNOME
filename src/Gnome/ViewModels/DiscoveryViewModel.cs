using Goo;
using Gnome.Models.Manifest;

namespace Gnome.ViewModels;

public sealed class DiscoveryViewModel
{
    private IReadOnlyList<ModManifest> allMods = [];

    public State<string> Query { get; } = new("");
    public State<ModSortField> SortField { get; } = new(ModSortField.Downloads);
    public State<ModSortDirection> SortDirection { get; } = new(ModSortDirection.Descending);
    public State<string> Category { get; } = new("All Categories");
    public State<string> Tag { get; } = new("All Tags");
    public State<string> Version { get; } = new("All Versions");
    public State<IReadOnlyList<ModManifest>> VisibleMods { get; } = new([]);
    public State<bool> IsLoading { get; } = new(false);
    public State<string?> Error { get; } = new((string?)null);
    public State<IReadOnlyList<string>> CategoryOptions { get; } = new(["All Categories"]);
    public State<IReadOnlyList<string>> TagOptions { get; } = new(["All Tags"]);
    public State<IReadOnlyList<string>> VersionOptions { get; } = new(["All Versions"]);

    public bool HasLoaded { get; private set; }

    public void SetLoading(bool value) => IsLoading.Set(value);

    public void SetError(string? value) => Error.Set(value);

    public void SetManifests(IReadOnlyList<ModManifest> manifests)
    {
        allMods = manifests;
        HasLoaded = true;
        UpdateFilterOptions();
        Recompute();
    }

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

    private void UpdateFilterOptions()
    {
        var categories = allMods
            .SelectMany(mod => mod.Artifacts)
            .Select(artifact => artifact.Category)
            .Where(category => !string.IsNullOrWhiteSpace(category))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(category => category, StringComparer.OrdinalIgnoreCase)
            .ToArray();
        CategoryOptions.Set(["All Categories", .. categories]);

        var tags = allMods
            .SelectMany(mod => mod.Tags)
            .Where(tag => !string.IsNullOrWhiteSpace(tag))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(tag => tag, StringComparer.OrdinalIgnoreCase)
            .ToArray();
        TagOptions.Set(["All Tags", .. tags]);

        var versions = allMods
            .SelectMany(mod => mod.Artifacts)
            .Select(artifact => artifact.GameVersion)
            .Where(version => !string.IsNullOrWhiteSpace(version))
            .Select(version => version!)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderByDescending(version => version, StringComparer.OrdinalIgnoreCase)
            .ToArray();
        VersionOptions.Set([.. versions, "All Versions"]);

        if (!ContainsIgnoreCase(VersionOptions.Value, Version.Value))
            Version.Set(versions.Length > 0 ? versions[0] : "All Versions");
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
        var query = Query.Value.Trim();
        if (query.Length > 0)
        {
            items = items.Where(mod =>
                mod.DisplayName.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                mod.Description.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                AnyAuthorContains(mod.Authors, query));
        }

        if (Category.Value != "All Categories")
        {
            items = items.Where(mod => HasArtifactCategory(mod.Artifacts, Category.Value));
        }

        if (Tag.Value != "All Tags")
        {
            items = items.Where(mod => HasTag(mod.Tags, Tag.Value));
        }

        if (Version.Value != "All Versions")
        {
            items = items.Where(mod => HasGameVersion(mod.Artifacts, Version.Value));
        }

        return items;
    }

    private IEnumerable<ModManifest> ApplySort(IEnumerable<ModManifest> items)
    {
        var sorted = SortField.Value switch
        {
            ModSortField.Downloads => items.OrderBy(mod => mod.DownloadCount),
            ModSortField.Name => items.OrderBy(mod => mod.DisplayName, StringComparer.OrdinalIgnoreCase),
            ModSortField.Author => items.OrderBy(GetFirstAuthor, StringComparer.OrdinalIgnoreCase),
            ModSortField.Version => items.OrderBy(GetLatestVersion, StringComparer.OrdinalIgnoreCase),
            _ => items,
        };

        return SortDirection.Value == ModSortDirection.Descending
            ? sorted.Reverse()
            : sorted;
    }

    private static string GetFirstAuthor(ModManifest mod) =>
        mod.Authors.Count > 0 ? mod.Authors[0] : "";

    private static string GetLatestVersion(ModManifest mod)
    {
        var latest = "";
        for (var i = 0; i < mod.Artifacts.Count; i++)
        {
            var version = mod.Artifacts[i].Version;
            if (string.Compare(version, latest, StringComparison.OrdinalIgnoreCase) > 0)
                latest = version;
        }

        return latest;
    }

    private static bool ContainsIgnoreCase(IReadOnlyList<string> values, string value)
    {
        for (var i = 0; i < values.Count; i++)
        {
            if (string.Equals(values[i], value, StringComparison.OrdinalIgnoreCase))
                return true;
        }

        return false;
    }

    private static bool AnyAuthorContains(IReadOnlyList<string> authors, string query)
    {
        for (var i = 0; i < authors.Count; i++)
        {
            if (authors[i].Contains(query, StringComparison.OrdinalIgnoreCase))
                return true;
        }

        return false;
    }

    private static bool HasArtifactCategory(IReadOnlyList<ModArtifact> artifacts, string category)
    {
        for (var i = 0; i < artifacts.Count; i++)
        {
            if (string.Equals(artifacts[i].Category, category, StringComparison.OrdinalIgnoreCase))
                return true;
        }

        return false;
    }

    private static bool HasTag(IReadOnlyList<string> tags, string tag)
    {
        for (var i = 0; i < tags.Count; i++)
        {
            if (string.Equals(tags[i], tag, StringComparison.OrdinalIgnoreCase))
                return true;
        }

        return false;
    }

    private static bool HasGameVersion(IReadOnlyList<ModArtifact> artifacts, string version)
    {
        for (var i = 0; i < artifacts.Count; i++)
        {
            if (string.Equals(artifacts[i].GameVersion, version, StringComparison.OrdinalIgnoreCase))
                return true;
        }

        return false;
    }
}
