namespace Gnome.Models.Profiles;

/// <summary>
/// Represents a game profile.
/// </summary>
public sealed record GameProfile
{
    /// <summary>
    /// Gets the profile identifier.
    /// </summary>
    /// <value>The unique identifier of the profile.</value>
    public required string Id { get; init; }

    /// <summary>
    /// Gets the profile name.
    /// </summary>
    /// <value>The name shown in the user interface.</value>
    public required string Name { get; init; }

    /// <summary>
    /// Gets the installed BepInEx version.
    /// </summary>
    /// <value>The BepInEx version installed in the profile, or <see langword="null" /> if BepInEx is not installed.</value>
    public string? BepInExVersion { get; init; }

    /// <summary>
    /// Gets the installed mods.
    /// </summary>
    /// <value>The mods installed in the profile. The default is an empty list.</value>
    public IReadOnlyList<ProfileMod> Mods { get; init; } = [];
}
