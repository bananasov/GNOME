using Goo;
using Gnome.Views;
using Gnome.Views.Components;

namespace Gnome;

public static class Program
{
    public static void Main()
    {
        Application.Configure("Gnome", "0.1.0", "com.github.bananasov.gnome");
        Application.Run(new Window
        {
            Title = "Gnome",
            Size = new LayoutSize(1180, 760),
            MinSize = new LayoutSize(900, 600),
            Decorated = false,
            ResizeBand = 6,
            Background = GnomeTheme.BackgroundColor,
            Foreground = GnomeTheme.TextColor,
            Theme = GnomeTheme.Create(),
            ThemeMode = ThemeMode.Dark,
            Root = new AppShell(),
        });
    }
}
