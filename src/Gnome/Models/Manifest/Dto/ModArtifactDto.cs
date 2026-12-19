using System.Text.Json.Serialization;

namespace Gnome.Models.Manifest.Dto;

/// <summary>
/// Represents a downloadable file in a manifest DTO.
/// </summary>
public sealed record ModArtifactDto
{
    /// <summary>
    /// Gets or sets the file name.
    /// </summary>
    /// <value>The name of the artifact file.</value>
    [JsonPropertyName("fileName")]
    public required string FileName { get; init; }

    /// <summary>
    /// Gets or sets the artifact version.
    /// </summary>
    /// <value>The version string of the artifact.</value>
    [JsonPropertyName("version")]
    public required string Version { get; init; }

    /// <summary>
    /// Gets or sets the artifact category.
    /// </summary>
    /// <value>The category of the artifact.</value>
    [JsonPropertyName("category")]
    public required string Category { get; init; }

    /// <summary>
    /// Gets or sets the artifact type.
    /// </summary>
    /// <value>The type of the artifact.</value>
    [JsonPropertyName("type")]
    public required string Type { get; init; }

    /// <summary>
    /// Gets or sets the game version.
    /// </summary>
    /// <value>The game version that the artifact targets, or <see langword="null" /> if the manifest does not specify a version.</value>
    [JsonPropertyName("gameVersion")]
    public string? GameVersion { get; init; }

    /// <summary>
    /// Gets or sets the download URL.
    /// </summary>
    /// <value>The URI string used to download the artifact.</value>
    [JsonPropertyName("downloadUrl")]
    public required string DownloadUrl { get; init; }

    /// <summary>
    /// Gets or sets the artifact hash.
    /// </summary>
    /// <value>The hash of the artifact file, or <see langword="null" /> if the manifest does not specify a hash.</value>
    [JsonPropertyName("hash")]
    public string? Hash { get; init; }

    /// <summary>
    /// Gets or sets the mod that this artifact extends.
    /// </summary>
    /// <value>The extended mod reference, or <see langword="null" /> if the artifact does not extend a mod.</value>
    [JsonPropertyName("extends")]
    public ModReferenceDto? Extends { get; init; }

    /// <summary>
    /// Gets or sets the dependencies of the artifact.
    /// </summary>
    /// <value>The list of required mod references, or <see langword="null" /> if the manifest does not specify dependencies.</value>
    [JsonPropertyName("dependencies")]
    public IReadOnlyList<ModReferenceDto>? Dependencies { get; init; }

    /// <summary>
    /// Gets or sets the incompatibilities of the artifact.
    /// </summary>
    /// <value>The list of incompatible mod references, or <see langword="null" /> if the manifest does not specify incompatibilities.</value>
    [JsonPropertyName("incompatibilities")]
    public IReadOnlyList<ModReferenceDto>? Incompatibilities { get; init; }

    /// <summary>
    /// Converts this DTO to an artifact model.
    /// </summary>
    /// <returns>The converted artifact model.</returns>
    public ModArtifact ToModel() => new()
    {
        FileName = FileName,
        Version = Version,
        Category = Category,
        Type = Type,
        GameVersion = GameVersion,
        DownloadUrl = new Uri(DownloadUrl),
        Hash = Hash,
        Extends = Extends?.ToModel(),
        Dependencies = Dependencies?.Select(reference => reference.ToModel()).ToArray() ?? [],
        Incompatibilities = Incompatibilities?.Select(reference => reference.ToModel()).ToArray() ?? [],
    };
}
