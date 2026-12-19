using Gnome.Models.Manifest;

namespace Gnome.Views.Components.Mods;

public readonly record struct ModTableProps
{
    public ModTableProps()
    {
    }

    public IReadOnlyList<ModManifest> Mods { get; init; } = [];
}
