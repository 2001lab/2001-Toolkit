using System.Runtime.InteropServices;
using System.Security.Principal;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using _2001toolkit.Core;

namespace _2001toolkit;

public partial class MainWindow : Window
{
    [DllImport("dwmapi.dll")]
    static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int value, int size);

    static readonly Dictionary<string, string> Titles = new()
    {
        ["Backup"] = "Configuration Backup",
        ["Stability"] = "Stability Monitor",
    };

    static readonly Dictionary<string, string> Subtitles = new()
    {
        ["Gaming"] = "Game Bar, Game Mode, GPU and scheduler settings",
        ["System"] = "Startup, power and background activity",
        ["Network"] = "Network latency settings",
        ["Updates"] = "Control how Windows Update behaves",
        ["Peripherals"] = "Mouse, keyboard and USB settings",
        ["Services"] = "Choose how services start. Changes apply after a restart",
        ["Backup"] = "See, undo, export and import every change made by this toolkit",
        ["Troubleshooting"] = "Fixes and resets",
        ["Stability"] = "Critical and Error entries from the System and Application logs",
    };

    static readonly Dictionary<string, Func<IEnumerable<Tweak>>> Pages = new()
    {
        ["Gaming"] = GamingTweaks.All,
        ["System"] = SystemTweaks.All,
        ["Network"] = NetworkTweaks.All,
        ["Updates"] = UpdatesTweaks.All,
        ["Peripherals"] = PeripheralsTweaks.All,
        ["Services"] = ServicesTweaks.All,
    };

    static Brush B(string hex) => (Brush)new BrushConverter().ConvertFromString(hex)!;

    static IEnumerable<Tweak> AllTweaks() => Pages.Values.SelectMany(f => f());

    readonly bool admin;
    string current = "Home";
    bool suppressSearch;

    public MainWindow()
    {
        InitializeComponent();
        admin = new WindowsPrincipal(WindowsIdentity.GetCurrent()).IsInRole(WindowsBuiltInRole.Administrator);
        AdminLabel.Text = admin ? "Administrator session" : "Not running as administrator";
        AdminLabel.Foreground = B(admin ? "#9A9A9A" : "#E8E8E8");
        LoadPage("Home");
    }

    protected override void OnSourceInitialized(EventArgs e)
    {
        base.OnSourceInitialized(e);
        var h = new WindowInteropHelper(this).Handle;
        int dark = 1, cap = 0x001B1B1B, txt = 0x00E6E6E6, border = 0x002E2E2E;
        DwmSetWindowAttribute(h, 20, ref dark, 4);
        DwmSetWindowAttribute(h, 35, ref cap, 4);
        DwmSetWindowAttribute(h, 36, ref txt, 4);
        DwmSetWindowAttribute(h, 34, ref border, 4);
    }

    private void Nav_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button b) return;
        suppressSearch = true;
        SearchBox.Text = "";
        suppressSearch = false;
        SearchHint.Visibility = Visibility.Visible;
        LoadPage(b.Tag?.ToString() ?? "");
    }

    private void Search_Changed(object sender, TextChangedEventArgs e)
    {
        SearchHint.Visibility = SearchBox.Text.Length == 0 ? Visibility.Visible : Visibility.Collapsed;
        if (suppressSearch) return;

        var q = SearchBox.Text.Trim();
        if (q.Length == 0) LoadPage(current == "Search" ? "Home" : current);
        else ShowSearch(q);
    }

    void Highlight(string? page)
    {
        foreach (var child in Nav.Children)
        {
            if (child is Button nb)
            {
                bool active = page != null && nb.Tag?.ToString() == page;
                nb.Background = active ? B("#2C2C2C") : Brushes.Transparent;
                nb.Foreground = active ? B("#FFFFFF") : B("#A8A8A8");
            }
        }
    }

    void ShowSearch(string q)
    {
        current = "Search";
        PageTitle.Visibility = Visibility.Visible;
        PageSubtitle.Visibility = Visibility.Visible;
        PageTitle.Text = "Search results";
        PageSubtitle.Text = $"Results for \"{q}\"";
        ViewLabel.Text = "Viewing: Search";
        CardHost.Children.Clear();
        Highlight(null);

        var found = AllTweaks().Where(t =>
            t.Name.Contains(q, StringComparison.OrdinalIgnoreCase) ||
            t.Description.Contains(q, StringComparison.OrdinalIgnoreCase)).ToList();

        if (found.Count == 0)
        {
            CardHost.Columns = 1;
            CardHost.Children.Add(new TextBlock { Text = "No tweaks found.", Opacity = 0.6 });
            return;
        }

        CardHost.Columns = 2;
        foreach (var t in found)
            CardHost.Children.Add(TweakCard.Create(t));
    }

    private void LoadPage(string page)
    {
        current = page;
        bool home = page == "Home";
        PageTitle.Visibility = home ? Visibility.Collapsed : Visibility.Visible;
        PageSubtitle.Visibility = home ? Visibility.Collapsed : Visibility.Visible;

        PageTitle.Text = Titles.GetValueOrDefault(page, page);
        PageSubtitle.Text = Subtitles.GetValueOrDefault(page, "");
        ViewLabel.Text = "Viewing: " + PageTitle.Text;
        CardHost.Children.Clear();
        Highlight(page);

        if (home)
        {
            CardHost.Columns = 1;
            CardHost.Children.Add(HomePage.Create(LoadPage, AllTweaks(), admin));
        }
        else if (page == "Backup")
        {
            CardHost.Columns = 1;
            CardHost.Children.Add(BackupPage.Create(AllTweaks(), () => LoadPage("Backup")));
        }
        else if (page == "Stability")
        {
            CardHost.Columns = 1;
            CardHost.Children.Add(StabilityPage.Create());
        }
        else if (page == "Troubleshooting")
        {
            CardHost.Columns = 1;
            CardHost.Children.Add(TroubleshootPage.Create());
        }
        else if (Pages.TryGetValue(page, out var getTweaks))
        {
            CardHost.Columns = 2;
            foreach (var t in getTweaks())
                CardHost.Children.Add(TweakCard.Create(t));
        }
        else
        {
            CardHost.Columns = 1;
            CardHost.Children.Add(new TextBlock { Text = "Coming soon...", Opacity = 0.6 });
        }
    }
}