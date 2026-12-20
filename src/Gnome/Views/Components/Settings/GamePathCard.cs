using Goo;
using Gnome.Models.Game;
using Gnome.Views.Components.Common;

namespace Gnome.Views.Components.Settings;

public sealed class GamePathCard : View
{
    public GameInstallation? Game { get; init; }

    protected override Blob Build()
    {
        var theme = Theme.Read()!;
        var game = Game;

        return new Surface
        {
            Padding = 16,
            Children =
            [
                new Column
                {
                    Gap = 4,
                    Children =
                    [
                        new Text
                        {
                            Content = "Game",
                            FontSize = 14,
                            FontWeight = 600,
                            Color = theme.Get(GnomeTheme.Text),
                        },
                        new Text
                        {
                            Content = game?.RootPath ?? "Nuclear Option not found",
                            FontSize = 13,
                            Color = theme.Get(GnomeTheme.TextMuted),
                        },
                        new Text
                        {
                            Content = game is null ? "" : $"Runtime: {game.Runtime}",
                            FontSize = 13,
                            Color = theme.Get(GnomeTheme.TextMuted),
                        },
                    ],
                },
            ],
        };
    }
}
