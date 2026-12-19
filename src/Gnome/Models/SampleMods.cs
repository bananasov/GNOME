using Gnome.Models.Manifest;

namespace Gnome.Models;

public static class SampleMods
{
    public static IReadOnlyList<ModManifest> Create() =>
    [
        new()
        {
            Id = "aryx.mc260",
            DisplayName = "Aryx-MC260-Chimera",
            Description = "A cargo plane mod for Nuclear Option.",
            Tags = ["mod", "aircraft", "blueprinter", "expeditionary"],
            Urls = [],
            Artifacts = [],
            Authors = ["aryx"],
            IsAiAssisted = false,
        }
    ];
}
