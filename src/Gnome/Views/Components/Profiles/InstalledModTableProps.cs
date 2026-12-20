using Gnome.Models.Profiles;

namespace Gnome.Views.Components.Profiles;

public readonly record struct InstalledModTableProps
{
    public InstalledModTableProps()
    {
    }

    public IReadOnlyList<ProfileMod> Mods { get; init; } = [];
    public Action<string> OnUninstall { get; init; } = static _ => { };
    public Action<string, bool> OnSetEnabled { get; init; } = static (_, _) => { };
}
