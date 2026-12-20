namespace Gnome.Models.Profiles;

/// <summary>
/// Represents a mod installed in a profile.
/// </summary>
public sealed record ProfileMod
{
    /// <summary>
    /// Gets the mod identifier.
    /// </summary>
    /// <value>The unique identifier of the mod.</value>
    public required string ModId { get; init; }

    /// <summary>
    /// Gets the display name.
    /// </summary>
    /// <value>The name shown in the user interface.</value>
    public required string DisplayName { get; init; }

    /// <summary>
    /// Gets the installed version.
    /// </summary>
    /// <value>The version string of the installed artifact.</value>
    public required string Version { get; init; }

    /// <summary>
    /// Gets a value that indicates whether the mod is enabled.
    /// </summary>
    /// <value><see langword="true" /> if the mod is enabled; otherwise, <see langword="false" />.</value>
    public bool Enabled { get; init; } = true;
}
