using Goo;
using Gnome.Models.Manifest;
using Gnome.Views.Components.Common;
using Gnome.Views.Components.Icons;

namespace Gnome.Views.Components.Mods;

public sealed class ModCard : View
{
    public ModManifest Mod { get; init; } = default!;
    public bool IsInstalling { get; init; }
    public Action OnDownload { get; init; } = static () => { };

    protected override Blob Build()
    {
        var theme = Theme.Read()!;

        return new Row
        {
            Width = Length.Percent(100),
            Height = 72,
            Padding = Edges.Horizontal(16),
            Gap = 12,
            AlignItems = AlignItems.Center,
            Overflow = Overflow.Hidden,
            BackgroundColor = theme.Get(GnomeTheme.Surface),
            BorderWidth = 1,
            BorderColor = theme.Get(GnomeTheme.Border),
            BorderRadius = 12,
            HoverStyle = new Style
            {
                BackgroundColor = theme.Get(GnomeTheme.SurfaceRaised),
            },
            Children =
            [
                new ModThumbnail
                {
                    HasIcon = Mod.ImageUrl is not null,
                },
                BuildText(theme),
                new Text
                {
                    Content = FormatDownloadCount(Mod.DownloadCount),
                    FontSize = 12,
                    Color = theme.Get(GnomeTheme.TextMuted),
                    TextWrap = TextWrap.NoWrap,
                    TextMaxLines = 1,
                    FlexShrink = 0,
                },
                BuildAction(theme),
            ],
        };
    }

    private Blob BuildAction(Theme theme)
    {
        if (IsInstalling)
        {
            return new Text
            {
                Content = "Installing...",
                FontSize = 12,
                Color = theme.Get(GnomeTheme.TextMuted),
                TextWrap = TextWrap.NoWrap,
                TextMaxLines = 1,
                FlexShrink = 0,
            };
        }

        return new IconButton
        {
            Source = LucideIcons.Download,
            AccessibilityName = $"Download {Mod.DisplayName}",
            OnClick = OnDownload,
        };
    }

    private Column BuildText(Theme theme)
    {
        return new Column
        {
            Flex = 1,
            MinWidth = 0,
            MinHeight = 0,
            Gap = 2,
            JustifyContent = JustifyContent.Center,
            Overflow = Overflow.Hidden,
            Children =
            [
                new Text
                {
                    Content = Mod.DisplayName,
                    FontSize = 14,
                    FontWeight = 600,
                    Color = theme.Get(GnomeTheme.Text),
                    TextWrap = TextWrap.NoWrap,
                    TextMaxLines = 1,
                    TextTrimming = TextTrimming.Ellipsis,
                },
                new Text
                {
                    Content = NormalizeDescription(Mod.Description),
                    FontSize = 12,
                    Color = theme.Get(GnomeTheme.TextMuted),
                    TextWrap = TextWrap.NoWrap,
                    TextMaxLines = 1,
                    TextTrimming = TextTrimming.Ellipsis,
                },
            ],
        };
    }

    private static string NormalizeDescription(string description) =>
        string.Join(' ', description.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));

    private static string FormatDownloadCount(int count) =>
        count == 1 ? "1 download" : $"{count:N0} downloads";
}
