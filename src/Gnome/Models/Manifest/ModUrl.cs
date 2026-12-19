namespace Gnome.Models.Manifest;

/// <summary>
/// Represents a named URL for a mod.
/// </summary>
public sealed record ModUrl
{
    /// <summary>
    /// Gets or sets the URL name.
    /// </summary>
    /// <value>The display name of the URL.</value>
    public required string Name { get; init; }

    /// <summary>
    /// Gets or sets the URL.
    /// </summary>
    /// <value>The URI of the mod resource.</value>
    public required Uri Url { get; init; }
}
