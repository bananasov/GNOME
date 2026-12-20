using Goo;
using Gnome.Models.Profiles;
using Gnome.Views.Components.Inputs;

namespace Gnome.Views.Components.Shell;

public sealed class ProfileSelector : View
{
    public IReadOnlyList<GameProfile> Profiles { get; init; } = [];
    public string ActiveProfileId { get; init; } = "";
    public Action<string> OnProfileChange { get; init; } = static _ => { };

    protected override Blob Build()
    {
        var options = new SelectOption[Profiles.Count == 0 ? 1 : Profiles.Count];

        if (Profiles.Count == 0)
        {
            options[0] = new SelectOption
            {
                Value = "",
                Label = "No profile",
            };
        }
        else
        {
            for (var i = 0; i < Profiles.Count; i++)
            {
                options[i] = new SelectOption
                {
                    Value = Profiles[i].Id,
                    Label = Profiles[i].Name,
                };
            }
        }

        return Cell.Mount<SelectProps, Select>(
            new SelectProps
            {
                Options = options,
                Value = ActiveProfileId,
                OnChange = OnProfileChange,
                Flat = true,
                AccessibilityName = "Profile",
                Width = 180,
            },
            "profile-select");
    }
}
