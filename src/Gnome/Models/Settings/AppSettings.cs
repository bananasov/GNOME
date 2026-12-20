namespace Gnome.Models.Settings;

/// <summary>
/// Represents persisted application settings.
/// </summary>
public sealed record AppSettings
{
    /// <summary>
    /// Gets the game installation path.
    /// </summary>
    /// <value>The manually selected game path, or <see langword="null" /> if the game is detected automatically.</value>
    public string? GamePath { get; init; }

    /// <summary>
    /// Gets the active profile identifier.
    /// </summary>
    /// <value>The identifier of the active profile, or <see langword="null" /> if no profile is active.</value>
    public string? ActiveProfileId { get; init; }
}
