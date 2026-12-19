namespace Gnome.Models.Manifest;

/// <summary>
/// Specifies the side that a mod runs on.
/// </summary>
public enum ClientOrServer
{
    /// <summary>
    /// Specifies that the mod runs on the client.
    /// </summary>
    Client,

    /// <summary>
    /// Specifies that the mod runs on the server.
    /// </summary>
    Server,

    /// <summary>
    /// Specifies that the mod runs on the client and the server.
    /// </summary>
    Both,
}
