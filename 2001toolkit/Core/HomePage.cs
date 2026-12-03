using Microsoft.Win32;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;

namespace _2001toolkit.Core;

public static class HomePage
{
    static Brush B(string hex) => TweakCard.B(hex);

    static string? RegStr(string path, string name)
    {
        using var k = Registry.LocalMachine.OpenSubKey(path);
        return k?.GetValue(name)?.ToString();
    }

    static string Cpu() =>
        RegStr(@"HARDWARE\DESCRIPTION\System\CentralProcessor\0", "ProcessorNameString")?.Trim() ?? "Unknown";

    static string Gpu()
    {
        var names = new List<string>();
        using var k = Registry.LocalMachine.OpenSubKey(
            @"SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}");
        if (k == null) return "Unknown";
        foreach (var n in k.GetSubKeyNames())
        {
            if (n.Length != 4) continue;
            using var s = k.OpenSubKey(n);
            var d = s?.GetValue("DriverDesc")?.ToString();
            if (!string.IsNullOrEmpty(d) && !d.Contains("Basic Display") && !names.Contains(d))
                names.Add(d);
        }
        return names.Count == 0 ? "Unknown" : string.Join(", ", names);
    }

    static string Ram()
    {
        double gb = GC.GetGCMemoryInfo().TotalAvailableMemoryBytes / 1024.0 / 1024 / 1024;
        return $"{Math.Round(gb)} GB";
    }

    static string Windows()
    {
        const string p = @"SOFTWARE\Microsoft\Windows NT\CurrentVersion";
        var name = RegStr(p, "ProductName") ?? "Windows";
        var ver = RegStr(p, "DisplayVersion") ?? "";
        var build = RegStr(p, "CurrentBuild") ?? "";
        var ubr = RegStr(p, "UBR") ?? "";
        if (int.TryParse(build, out int b) && b >= 22000) name = name.Replace("Windows 10", "Windows 11");
        return $"{name}  {ver}  (Build {build}.{ubr})";
    }

    static string Uptime()
    {
        var t = TimeSpan.FromMilliseconds(Environment.TickCount64);
        if (t.TotalDays >= 1) return $"{(int)t.TotalDays}d {t.Hours}h";
        if (t.TotalHours >= 1) return $"{(int)t.TotalHours}h {t.Minutes}m";
        return $"{t.Minutes}m";
    }

    static async Task CreateRestorePoint()
    {
        string result = await Task.Run(() =>
        {
            var psi = new ProcessStartInfo("powershell.exe",
                "-NoProfile -Command \"Enable-ComputerRestore -Drive 'C:\\'; " +
                "Checkpoint-Computer -Description '2001 Toolkit' -RestorePointType MODIFY_SETTINGS -ErrorAction Stop\"")
            {
                CreateNoWindow = true,
                UseShellExecute = false,
                RedirectStandardError = true
            };
            using var p = Process.Start(psi)!;
            string err = p.StandardError.ReadToEnd();
            p.WaitForExit();
            return p.ExitCode == 0 && string.IsNullOrWhiteSpace(err) ? "" : err.Trim();
        });

        if (result == "")
            MessageBox.Show("Restore point created. If you do not see it, Windows allows only one per 24 hours by default.", "Restore Point");
        else
            MessageBox.Show("Could not create a restore point:\n\n" + result, "Restore Point");
    }

    static UIElement Row(string label, string value)
    {
        var p = new StackPanel { Margin = new Thickness(0, 0, 0, 12) };
        p.Children.Add(new TextBlock { Text = label.ToUpper(), FontSize = 10, Foreground = B("#707070") });
        p.Children.Add(new TextBlock
        {
            Text = value,
            FontSize = 14,
            Foreground = B("#E6E6E6"),
            TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(0, 2, 0, 0)
        });
        return p;
    }

    static UIElement Tile(string big, string label, string? buttonText = null, Func<Task>? onClick = null)
    {
        var text = new StackPanel();
        text.Children.Add(new TextBlock { Text = big, FontSize = 30, FontWeight = FontWeights.SemiBold, Foreground = B("#F5F5F5") });
        text.Children.Add(new TextBlock { Text = label, FontSize = 12, Foreground = B("#8A8A8A"), Margin = new Thickness(0, 2, 0, 0) });

        var grid = new Grid { MinHeight = 90 };
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        grid.Children.Add(text);

        if (buttonText != null && onClick != null)
        {
            var b = TweakCard.Btn(buttonText, false);
            b.Padding = new Thickness(10, 3, 10, 3);
            b.Margin = new Thickness(8, 0, 0, 0);
            b.FontSize = 12;
            b.VerticalAlignment = VerticalAlignment.Bottom;
            b.HorizontalAlignment = HorizontalAlignment.Right;
            b.Click += async (_, _) =>
            {
                try { await onClick(); }
                catch (Exception ex) { MessageBox.Show(ex.Message, "Error"); }
            };
            Grid.SetColumn(b, 1);
            grid.Children.Add(b);
        }

        return TweakCard.Card(grid, new Thickness(0, 0, 14, 0));
    }

    public static UIElement Create(Action<string> navigate, IEnumerable<Tweak> all, bool admin)
    {
        var list = all.ToList();
        int changed = list.Count(t => t.HasBackup());
        var root = new StackPanel();

        // Hero
        var hero = new StackPanel();
        hero.Children.Add(new TextBlock { Text = "WELCOME TO", FontSize = 11, Foreground = B("#808080") });
        hero.Children.Add(new TextBlock
        {
            Text = "2001 Toolkit",
            FontSize = 40,
            FontWeight = FontWeights.Bold,
            Foreground = B("#FFFFFF"),
            Margin = new Thickness(0, 2, 0, 0)
        });
        hero.Children.Add(new TextBlock
        {
            Text = "Tune Windows for gaming and performance, safely.",
            FontSize = 16,
            Foreground = B("#BDBDBD"),
            Margin = new Thickness(0, 6, 0, 0)
        });
        hero.Children.Add(new TextBlock
        {
            Text = "Every change is backed up first and can be undone with one click.",
            FontSize = 13,
            Foreground = B("#8A8A8A"),
            Margin = new Thickness(0, 4, 0, 16)
        });

        var go = new WrapPanel();
        foreach (var (text, tag, primary) in new[]
        {
            ("Open Gaming", "Gaming", true),
            ("Services", "Services", false),
            ("Configuration Backup", "Backup", false),
        })
        {
            var b = TweakCard.Btn(text, primary);
            b.Click += (_, _) => navigate(tag);
            go.Children.Add(b);
        }
        hero.Children.Add(go);

        var heroCard = TweakCard.Card(hero, new Thickness(0, 0, 0, 14));
        heroCard.Padding = new Thickness(28, 26, 28, 18);
        heroCard.Background = B("#202020");
        root.Children.Add(heroCard);

        // Stats
        var stats = new UniformGrid { Columns = 3, Margin = new Thickness(0, 0, 0, 14) };
        stats.Children.Add(Tile(list.Count.ToString(), "Tweaks available"));
        stats.Children.Add(Tile(changed.ToString(), "Changed by you", "View",
            () => { navigate("Backup"); return Task.CompletedTask; }));
        stats.Children.Add(Tile(Uptime(), "System uptime", "Restore Point", CreateRestorePoint));
        root.Children.Add(stats);

        // System
        var sys = new StackPanel();
        sys.Children.Add(new TextBlock
        {
            Text = "This PC",
            FontSize = 15,
            FontWeight = FontWeights.SemiBold,
            Foreground = B("#F0F0F0"),
            Margin = new Thickness(0, 0, 0, 14)
        });
        sys.Children.Add(Row("Processor", $"{Cpu()}  ({Environment.ProcessorCount} logical processors)"));
        sys.Children.Add(Row("Graphics", Gpu()));
        sys.Children.Add(Row("Memory", Ram()));
        sys.Children.Add(Row("Windows", Windows()));
        root.Children.Add(TweakCard.Card(sys, new Thickness(0, 0, 0, 14)));

        // Tips
        var tips = new StackPanel();
        tips.Children.Add(new TextBlock
        {
            Text = "Good to know",
            FontSize = 15,
            FontWeight = FontWeights.SemiBold,
            Foreground = B("#F0F0F0"),
            Margin = new Thickness(0, 0, 0, 8)
        });
        tips.Children.Add(new TextBlock
        {
            Text = "•  Create a Windows restore point before big changes.\n" +
                   "•  Change one thing at a time, then test your games.\n" +
                   "•  Some changes need a restart to take effect.\n" +
                   "•  Not every tweak helps every PC. Keep only what works for you.",
            Foreground = B("#9A9A9A"),
            TextWrapping = TextWrapping.Wrap,
            LineHeight = 22
        });
        root.Children.Add(TweakCard.Card(tips, new Thickness(0)));

        return root;
    }
}