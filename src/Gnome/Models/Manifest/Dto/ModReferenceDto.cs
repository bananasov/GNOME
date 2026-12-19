using System.Text.Json.Serialization;

namespace Gnome.Models.Manifest.Dto;

/// <summary>
/// Represents a mod reference in a manifest DTO.
/// </summary>
public sealed record ModReferenceDto
{
    /// <summary>
    /// Gets or sets the mod identifier.
    /// </summary>
    /// <value>The unique identifier of the mod.</value>
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    /// <summary>
    /// Gets or sets the mod version.
    /// </summary>
    /// <value>The version string of the mod.</value>
    [JsonPropertyName("version")]
    public required string Version { get; init; }

    /// <summary>
    /// Converts this DTO to a reference model.
    /// </summary>
    /// <returns>The converted reference model.</returns>
    public ModReference ToModel() => new()
    {
        Id = Id,
        Version = Version,
    };
}
