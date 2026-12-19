namespace Gnome.Models.Manifest;

/// <summary>
/// Represents a mod manifest.
/// </summary>
public sealed record ModManifest
{
    /// <summary>
    /// Gets or sets the mod identifier.
    /// </summary>
    /// <value>The unique identifier of the mod.</value>
    public required string Id { get; init; }

    /// <summary>
    /// Gets or sets the display name.
    /// </summary>
    /// <value>The name shown in the user interface.</value>
    public required string DisplayName { get; init; }

    /// <summary>
    /// Gets or sets the description.
    /// </summary>
    /// <value>The description of the mod.</value>
    public required string Description { get; init; }

    /// <summary>
    /// Gets or sets the tags.
    /// </summary>
    /// <value>The list of tags for the mod. The default is an empty list.</value>
    public IReadOnlyList<string> Tags { get; init; } = [];

    /// <summary>
    /// Gets or sets the image URL.
    /// </summary>
    /// <value>The URI of the mod image, or <see langword="null" /> if the manifest does not specify an image.</value>
    public Uri? ImageUrl { get; init; }

    /// <summary>
    /// Gets or sets the image hash.
    /// </summary>
    /// <value>The hash of the mod image, or <see langword="null" /> if the manifest does not specify a hash.</value>
    public string? ImageHash { get; init; }

    /// <summary>
    /// Gets or sets the URLs.
    /// </summary>
    /// <value>The list of named URLs for the mod.</value>
    public required IReadOnlyList<ModUrl> Urls { get; init; }

    /// <summary>
    /// Gets or sets the authors.
    /// </summary>
    /// <value>The list of mod authors.</value>
    public required IReadOnlyList<string> Authors { get; init; }

    /// <summary>
    /// Gets or sets the client or server side.
    /// </summary>
    /// <value>The side that the mod runs on, or <see langword="null" /> if the manifest does not specify a side.</value>
    public ClientOrServer? IsClientOrServer { get; init; }

    /// <summary>
    /// Gets or sets the GitHub owner.
    /// </summary>
    /// <value>The GitHub user or organization name, or <see langword="null" /> if the manifest does not specify an owner.</value>
    public string? GithubOwner { get; init; }

    /// <summary>
    /// Gets or sets the GitHub repository name.
    /// </summary>
    /// <value>The GitHub repository name, or <see langword="null" /> if the manifest does not specify a repository.</value>
    public string? GithubRepoName { get; init; }

    /// <summary>
    /// Gets or sets a value that indicates whether artifacts update automatically.
    /// </summary>
    /// <value><see langword="true" /> if artifacts update automatically; <see langword="false" /> if artifacts do not update automatically; otherwise, <see langword="null" />.</value>
    public bool? AutoUpdateArtifacts { get; init; }

    /// <summary>
    /// Gets or sets a value that indicates whether AI assisted the mod.
    /// </summary>
    /// <value><see langword="true" /> if AI assisted the mod; otherwise, <see langword="false" />.</value>
    public required bool IsAiAssisted { get; init; }

    /// <summary>
    /// Gets or sets the release tag prefix.
    /// </summary>
    /// <value>The prefix for release tags, or <see langword="null" /> if the manifest does not specify a prefix.</value>
    public string? ReleaseTagPrefix { get; init; }

    /// <summary>
    /// Gets or sets the release asset name.
    /// </summary>
    /// <value>The name of the release asset, or <see langword="null" /> if the manifest does not specify an asset name.</value>
    public string? ReleaseAssetName { get; init; }

    /// <summary>
    /// Gets or sets the artifacts.
    /// </summary>
    /// <value>The list of downloadable artifacts for the mod.</value>
    public required IReadOnlyList<ModArtifact> Artifacts { get; init; }

    /// <summary>
    /// Gets or sets the download count.
    /// </summary>
    /// <value>The number of downloads. The default is 0.</value>
    public int DownloadCount { get; init; }
}
