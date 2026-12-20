namespace Gnome.Models.Game;

/// <summary>
/// Represents a detected Nuclear Option installation.
/// </summary>
public sealed record GameInstallation
{
    /// <summary>
    /// Gets the game root directory.
    /// </summary>
    /// <value>The directory that contains the game executable.</value>
    public required string RootPath { get; init; }

    /// <summary>
    /// Gets the game executable path.
    /// </summary>
    /// <value>The full path to the game executable.</value>
    public required string ExecutablePath { get; init; }

    /// <summary>
    /// Gets the game data directory.
    /// </summary>
    /// <value>The directory that contains the Unity data files.</value>
    public required string DataPath { get; init; }

    /// <summary>
    /// Gets the managed assemblies directory.
    /// </summary>
    /// <value>The directory that contains the game's managed assemblies.</value>
    public required string ManagedPath { get; init; }

    /// <summary>
    /// Gets the Unity runtime.
    /// </summary>
    /// <value>The runtime used by the game.</value>
    public required GameRuntime Runtime { get; init; }
}
