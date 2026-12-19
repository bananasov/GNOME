using System.Text.Json.Serialization;

namespace Gnome.Models.Manifest.Dto;

/// <summary>
/// Represents a mod manifest DTO.
/// </summary>
public sealed record ModManifestDto
{
    /// <summary>
    /// Gets or sets the mod identifier.
    /// </summary>
    /// <value>The unique identifier of the mod.</value>
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    /// <summary>
    /// Gets or sets the display name.
    /// </summary>
    /// <value>The name shown in the user interface.</value>
    [JsonPropertyName("displayName")]
    public required string DisplayName { get; init; }

    /// <summary>
    /// Gets or sets the description.
    /// </summary>
    /// <value>The description of the mod.</value>
    [JsonPropertyName("description")]
    public required string Description { get; init; }

    /// <summary>
    /// Gets or sets the tags.
    /// </summary>
    /// <value>The list of tags for the mod, or <see langword="null" /> if the manifest does not specify tags.</value>
    [JsonPropertyName("tags")]
    public IReadOnlyList<string>? Tags { get; init; }

    /// <summary>
    /// Gets or sets the image URL.
    /// </summary>
    /// <value>The URI string of the mod image, or <see langword="null" /> if the manifest does not specify an image.</value>
    [JsonPropertyName("imageUrl")]
    public string? ImageUrl { get; init; }

    /// <summary>
    /// Gets or sets the image hash.
    /// </summary>
    /// <value>The hash of the mod image, or <see langword="null" /> if the manifest does not specify a hash.</value>
    [JsonPropertyName("imageHash")]
    public string? ImageHash { get; init; }

    /// <summary>
    /// Gets or sets the URLs.
    /// </summary>
    /// <value>The list of named URLs for the mod.</value>
    [JsonPropertyName("urls")]
    public required IReadOnlyList<ModUrlDto> Urls { get; init; }

    /// <summary>
    /// Gets or sets the authors.
    /// </summary>
    /// <value>The list of mod authors.</value>
    [JsonPropertyName("authors")]
    public required IReadOnlyList<string> Authors { get; init; }

    /// <summary>
    /// Gets or sets the client or server side.
    /// </summary>
    /// <value>The side that the mod runs on, or <see langword="null" /> if the manifest does not specify a side.</value>
    [JsonPropertyName("isClientOrServer")]
    public string? IsClientOrServer { get; init; }

    /// <summary>
    /// Gets or sets the GitHub owner.
    /// </summary>
    /// <value>The GitHub user or organization name, or <see langword="null" /> if the manifest does not specify an owner.</value>
    [JsonPropertyName("githubOwner")]
    public string? GithubOwner { get; init; }

    /// <summary>
    /// Gets or sets the GitHub repository name.
    /// </summary>
    /// <value>The GitHub repository name, or <see langword="null" /> if the manifest does not specify a repository.</value>
    [JsonPropertyName("githubRepoName")]
    public string? GithubRepoName { get; init; }

    /// <summary>
    /// Gets or sets the auto-update flag.
    /// </summary>
    /// <value>The string value <c>True</c> or <c>False</c>, or <see langword="null" /> if the manifest does not specify a value.</value>
    [JsonPropertyName("autoUpdateArtifacts")]
    public string? AutoUpdateArtifacts { get; init; }

    /// <summary>
    /// Gets or sets the AI-assisted flag.
    /// </summary>
    /// <value>The string value <c>True</c> or <c>False</c>.</value>
    [JsonPropertyName("isAiAssisted")]
    public string? IsAiAssisted { get; init; }

    /// <summary>
    /// Gets or sets the release tag prefix.
    /// </summary>
    /// <value>The prefix for release tags, or <see langword="null" /> if the manifest does not specify a prefix.</value>
    [JsonPropertyName("releaseTagPrefix")]
    public string? ReleaseTagPrefix { get; init; }

    /// <summary>
    /// Gets or sets the release asset name.
    /// </summary>
    /// <value>The name of the release asset, or <see langword="null" /> if the manifest does not specify an asset name.</value>
    [JsonPropertyName("releaseAssetName")]
    public string? ReleaseAssetName { get; init; }

    /// <summary>
    /// Gets or sets the artifacts.
    /// </summary>
    /// <value>The list of downloadable artifacts for the mod.</value>
    [JsonPropertyName("artifacts")]
    public required IReadOnlyList<ModArtifactDto> Artifacts { get; init; }

    /// <summary>
    /// Gets or sets the download count.
    /// </summary>
    /// <value>The number of downloads. The default is 0.</value>
    [JsonPropertyName("downloadCount")]
    public int DownloadCount { get; init; }

    /// <summary>
    /// Converts this DTO to a manifest model.
    /// </summary>
    /// <returns>The converted manifest model.</returns>
    public ModManifest ToModel() => new()
    {
        Id = Id,
        DisplayName = DisplayName,
        Description = Description,
        Tags = Tags ?? [],
        ImageUrl = ImageUrl is { } imageUrl ? new Uri(imageUrl) : null,
        ImageHash = ImageHash,
        Urls = [.. Urls.Select(url => url.ToModel())],
        Authors = Authors,
        IsClientOrServer = ParseClientOrServer(IsClientOrServer),
        GithubOwner = GithubOwner,
        GithubRepoName = GithubRepoName,
        AutoUpdateArtifacts = ParseBoolean(AutoUpdateArtifacts),
        IsAiAssisted = ParseBoolean(IsAiAssisted) ?? false,
        ReleaseTagPrefix = ReleaseTagPrefix,
        ReleaseAssetName = ReleaseAssetName,
        Artifacts = [.. Artifacts.Select(artifact => artifact.ToModel())],
        DownloadCount = DownloadCount,
    };

    private static ClientOrServer? ParseClientOrServer(string? value) => value switch
    {
        "Client" => ClientOrServer.Client,
        "Server" => ClientOrServer.Server,
        "Both" => ClientOrServer.Both,
        _ => null,
    };

    private static bool? ParseBoolean(string? value) => value switch
    {
        "True" => true,
        "False" => false,
        _ => null,
    };
}
