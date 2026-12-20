namespace Gnome.Models.Game;

/// <summary>
/// Identifies the Unity runtime used by a game installation.
/// </summary>
public enum GameRuntime
{
    /// <summary>
    /// The runtime could not be determined.
    /// </summary>
    Unknown,

    /// <summary>
    /// The game uses the Mono runtime.
    /// </summary>
    Mono,

    /// <summary>
    /// The game uses the IL2CPP runtime.
    /// </summary>
    Il2Cpp,
}
