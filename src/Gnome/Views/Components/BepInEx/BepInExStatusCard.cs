using Goo;
using Gnome.Models.BepInEx;
using Gnome.Views.Components.Common;

namespace Gnome.Views.Components.BepInEx;

public sealed class BepInExStatusCard : View
{
    public BepInExInstallation? BepInEx { get; init; }
    public DoorstopInstallation? Doorstop { get; init; }
    public bool IsBusy { get; init; }
    public Action? OnInstall { get; init; }

    protected override Blob Build()
    {
        var theme = Theme.Read()!;
        var installed = BepInEx is not null;
        var warning = !installed;
        var status = installed
            ? $"BepInEx {BepInEx!.Version}"
            : "BepInEx is not installed";

        var children = new List<Blob>
        {
            new Text
            {
                Content = "BepInEx",
                FontSize = 14,
                FontWeight = 600,
                Color = theme.Get(GnomeTheme.Text),
            },
            new Text
            {
                Content = status,
                FontSize = 13,
                Color = warning
                    ? theme.Get(GnomeTheme.Warning)
                    : theme.Get(GnomeTheme.TextMuted),
            },
        };

        if (Doorstop is not null)
        {
            children.Add(new Text
            {
                Content = Doorstop.Version is null
                    ? "Doorstop proxy installed"
                    : $"Doorstop {Doorstop.Version}",
                FontSize = 13,
                Color = theme.Get(GnomeTheme.TextMuted),
            });
        }

        if (OnInstall is not null)
        {
            children.Add(new Button
            {
                Height = 34,
                Padding = Edges.Horizontal(14),
                BorderRadius = 8,
                BackgroundColor = theme.Get(GnomeTheme.SurfaceRaised),
                Cursor = Cursor.Pointer,
                OnClick = OnInstall,
                Children =
                [
                    new Text
                    {
                        Content = IsBusy
                            ? "Installing..."
                            : installed
                                ? "Reinstall BepInEx"
                                : "Install BepInEx",
                        FontSize = 14,
                        Color = theme.Get(GnomeTheme.Text),
                    },
                ],
            });
        }

        return new Surface
        {
            Padding = 16,
            Children =
            [
                new Column
                {
                    Gap = 4,
                    Children = children,
                },
            ],
        };
    }
}
