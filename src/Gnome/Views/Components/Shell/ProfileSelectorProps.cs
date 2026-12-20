using Gnome.Models.Profiles;

namespace Gnome.Views.Components.Shell;

public readonly record struct ProfileSelectorProps
{
    public ProfileSelectorProps()
    {
    }

    public IReadOnlyList<GameProfile> Profiles { get; init; } = [];
    public string ActiveProfileId { get; init; } = "";
    public Action<string> OnProfileChange { get; init; } = static _ => { };
    public Action<string> OnCreate { get; init; } = static _ => { };
    public Action<string> OnDelete { get; init; } = static _ => { };
}
