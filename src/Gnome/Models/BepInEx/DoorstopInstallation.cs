namespace Gnome.Models.BepInEx;

/// <summary>
/// Represents a Doorstop proxy installation in the game directory.
/// </summary>
public sealed record DoorstopInstallation
{
    /// <summary>
    /// Gets the Doorstop version.
    /// </summary>
    /// <value>The Doorstop version string, or <see langword="null" /> if it could not be determined.</value>
    public string? Version { get; init; }

    /// <summary>
    /// Gets the proxy DLL path.
    /// </summary>
    /// <value>The full path to the Doorstop proxy DLL.</value>
    public required string ProxyPath { get; init; }

    /// <summary>
    /// Gets the configuration file path.
    /// </summary>
    /// <value>The full path to <c>doorstop_config.ini</c>.</value>
    public required string ConfigPath { get; init; }

    /// <summary>
    /// Gets a value that indicates whether Doorstop supports command-line overrides.
    /// </summary>
    /// <value><see langword="true" /> if Doorstop 4 or later is installed; otherwise, <see langword="false" />.</value>
    public required bool SupportsCliOverrides { get; init; }
}
