using System.Text.Json.Serialization;

namespace Gnome.Models.Manifest.Dto;

/// <summary>
/// Represents a named URL in a manifest DTO.
/// </summary>
public sealed record ModUrlDto
{
    /// <summary>
    /// Gets or sets the URL name.
    /// </summary>
    /// <value>The display name of the URL.</value>
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>
    /// Gets or sets the URL.
    /// </summary>
    /// <value>The URI string of the mod resource.</value>
    [JsonPropertyName("url")]
    public required string Url { get; init; }

    /// <summary>
    /// Converts this DTO to a URL model.
    /// </summary>
    /// <returns>The converted URL model.</returns>
    public ModUrl ToModel() => new()
    {
        Name = Name,
        Url = new Uri(Url),
    };
}
