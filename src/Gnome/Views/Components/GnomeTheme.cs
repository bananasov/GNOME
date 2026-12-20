using Goo;

namespace Gnome.Views.Components;

public static class GnomeTheme
{
    public static readonly Color BackgroundColor = Color.Hex(0x06111B);
    public static readonly Color SurfaceColor = Color.Hex(0x0E1D2B);
    public static readonly Color SurfaceRaisedColor = Color.Hex(0x122536);
    public static readonly Color SurfacePressedColor = Color.Hex(0x183044);
    public static readonly Color PrimaryColor = Color.Hex(0xff8a78);
    public static readonly Color DangerColor = Color.Hex(0xFF3355);
    public static readonly Color WarningColor = Color.Hex(0xFFB020);
    public static readonly Color SuccessColor = Color.Hex(0x93E9C0);
    public static readonly Color TextColor = Color.Hex(0xFFF0F3);
    public static readonly Color TextMutedColor = Color.Hex(0xFFF0F3).WithOpacity(0.58);
    public static readonly Color BorderColor = Color.Hex(0x1B3448);
    public static readonly Color SelectedBackgroundColor = Color.Hex(0x2A2D34);

    public static readonly ThemeKey<Color> Background = new("background", BackgroundColor);
    public static readonly ThemeKey<Color> Surface = new("surface", SurfaceColor);
    public static readonly ThemeKey<Color> SurfaceRaised = new("surfaceRaised", SurfaceRaisedColor);
    public static readonly ThemeKey<Color> SurfacePressed = new("surfacePressed", SurfacePressedColor);
    public static readonly ThemeKey<Color> Primary = new("primary", PrimaryColor);
    public static readonly ThemeKey<Color> Danger = new("danger", DangerColor);
    public static readonly ThemeKey<Color> Warning = new("warning", WarningColor);
    public static readonly ThemeKey<Color> Success = new("success", SuccessColor);
    public static readonly ThemeKey<Color> Text = new("text", TextColor);
    public static readonly ThemeKey<Color> TextMuted = new("textMuted", TextMutedColor);
    public static readonly ThemeKey<Color> Border = new("border", BorderColor);
    public static readonly ThemeKey<Color> SelectedBackground = new("selectedBackground", SelectedBackgroundColor);

    public static readonly Scrollbar ListScrollbar = new()
    {
        Visibility = ScrollbarVisibility.Auto,
        Thickness = 8,
        ThumbThickness = 6,
        Radius = 3,
        ThumbColor = Color.Hex(0x2A4358),
        ThumbHoverColor = Color.Hex(0x3A5A75),
        ThumbActiveColor = PrimaryColor,
        TrackColor = Color.Transparent,
        HideDelay = TimeSpan.FromMilliseconds(900),
        FadeDuration = TimeSpan.FromMilliseconds(180),
    };

    public static Theme Create()
    {
        var theme = new Theme
        {
            BackgroundColor = BackgroundColor,
            Color = TextColor,
            FontFamily = "Segoe UI, Inter, Noto Sans, sans-serif",
            FontSize = 14,
            Text = new Style
            {
                Color = TextColor,
                FontSize = 14,
            },
            Button = new Style
            {
                BackgroundColor = Color.Transparent,
                Color = TextColor,
                BorderRadius = 8,
                Padding = Edges.Horizontal(12),
                Cursor = Cursor.Pointer,
            },
            TextEntry = new Style
            {
                BackgroundColor = Color.Transparent,
                Color = TextColor,
                PlaceholderColor = TextMutedColor,
                CaretColor = PrimaryColor,
                SelectionColor = PrimaryColor.WithOpacity(0.3),
                BorderWidth = 0,
                Padding = 0,
                FontSize = 14,
            },

            Scrollbar = ListScrollbar,
        };

        return theme
            .With(Background, BackgroundColor)
            .With(Surface, SurfaceColor)
            .With(SurfaceRaised, SurfaceRaisedColor)
            .With(SurfacePressed, SurfacePressedColor)
            .With(Primary, PrimaryColor)
            .With(Danger, DangerColor)
            .With(Warning, WarningColor)
            .With(Success, SuccessColor)
            .With(Text, TextColor)
            .With(TextMuted, TextMutedColor)
            .With(Border, BorderColor)
            .With(SelectedBackground, SelectedBackgroundColor);
    }
}
