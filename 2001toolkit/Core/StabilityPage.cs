using Microsoft.Win32;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;

namespace _2001toolkit.Core;

public record LogEntry(string Time, string Level, string Log, string Source, string Id, string Message);

public static class StabilityPage
{
    static Brush B(string h) => TweakCard.B(h);

    static async Task<List<LogEntry>> Query(int hours)
    {
        string script =
            "$ErrorActionPreference='SilentlyContinue';" +
            "[Console]::OutputEncoding=[Text.Encoding]::UTF8;" +
            "$e=@(Get-WinEvent -FilterHashtable @{LogName='System','Application';Level=1,2;StartTime=(Get-Date).AddHours(-" + hours + ")} -MaxEvents 1000 | ForEach-Object { " +
            "[pscustomobject]@{Time=$_.TimeCreated.ToString('yyyy-MM-dd HH:mm');Lvl=[int]$_.Level;Log=[string]$_.LogName;" +
            "Source=[string]$_.ProviderName;Id=[string]$_.Id;Message=([string]$_.Message).Split([char]10)[0].Trim()} });" +
            "ConvertTo-Json -InputObject $e -Compress";

        string encoded = Convert.ToBase64String(Encoding.Unicode.GetBytes(script));

        return await Task.Run(() =>
        {
            var psi = new ProcessStartInfo("powershell.exe", "-NoProfile -NonInteractive -EncodedCommand " + encoded)
            {
                CreateNoWindow = true,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                StandardOutputEncoding = Encoding.UTF8
            };
            using var p = Process.Start(psi)!;
            string output = p.StandardOutput.ReadToEnd().Trim();
            p.WaitForExit();

            var list = new List<LogEntry>();
            if (output.Length == 0) return list;

            using var doc = JsonDocument.Parse(output);
            if (doc.RootElement.ValueKind != JsonValueKind.Array) return list;

            foreach (var el in doc.RootElement.EnumerateArray())
            {
                string S(string n) => el.TryGetProperty(n, out var v) ? (v.ToString() ?? "") : "";
                int lvl = el.TryGetProperty("Lvl", out var l) && l.TryGetInt32(out int li) ? li : 2;
                string msg = S("Message");
                if (msg.Length > 400) msg = msg[..400];
                list.Add(new LogEntry(S("Time"), lvl == 1 ? "Critical" : "Error", S("Log"), S("Source"), S("Id"), msg));
            }
            return list;
        });
    }

    static string Csv(string s)
    {
        if (s.Length > 0 && "=+-@".Contains(s[0])) s = "'" + s;
        return "\"" + s.Replace("\"", "\"\"") + "\"";
    }

    static UIElement Tile(string big, string label)
    {
        var p = new StackPanel();
        p.Children.Add(new TextBlock { Text = big, FontSize = 28, FontWeight = FontWeights.SemiBold, Foreground = B("#F5F5F5") });
        p.Children.Add(new TextBlock { Text = label, FontSize = 12, Foreground = B("#8A8A8A") });
        return TweakCard.Card(p, new Thickness(0, 0, 12, 0));
    }

    static UIElement RowOf(string time, string level, string log, string source, string msg, bool header)
    {
        var g = new Grid { Margin = new Thickness(0, 0, 0, header ? 8 : 6) };
        double[] w = { 130, 70, 90, 230 };
        foreach (var x in w) g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(x) });
        g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

        string[] vals = { time, level, log, source, msg };
        for (int i = 0; i < vals.Length; i++)
        {
            var t = new TextBlock
            {
                Text = vals[i],
                FontSize = 12,
                TextTrimming = TextTrimming.CharacterEllipsis,
                Foreground = B(header ? "#707070" : "#D0D0D0"),
                Margin = new Thickness(0, 0, 10, 0),
                ToolTip = header ? null : vals[i]
            };
            Grid.SetColumn(t, i);
            g.Children.Add(t);
        }
        return g;
    }

    public static UIElement Create()
    {
        var root = new StackPanel();
        var entries = new List<LogEntry>();
        int hours = 168;

        var status = new TextBlock { Foreground = B("#9A9A9A"), Margin = new Thickness(0, 0, 0, 12) };
        var tiles = new UniformGrid { Columns = 4, Margin = new Thickness(0, 0, 0, 14) };
        var listHost = new StackPanel();
        var rangeBtns = new List<(Button b, int h)>();

        void Render()
        {
            tiles.Children.Clear();
            int crit = entries.Count(x => x.Level == "Critical");
            int sys = entries.Count(x => x.Level == "Error" && x.Log == "System");
            int app = entries.Count(x => x.Level == "Error" && x.Log == "Application");
            tiles.Children.Add(Tile(crit.ToString(), "Critical"));
            tiles.Children.Add(Tile(sys.ToString(), "System errors"));
            tiles.Children.Add(Tile(app.ToString(), "App errors"));
            tiles.Children.Add(Tile(entries.Count.ToString(), "Total"));

            listHost.Children.Clear();
            listHost.Children.Add(RowOf("TIME", "LEVEL", "LOG", "SOURCE / ID", "DETAIL", true));
            foreach (var e in entries.Take(300))
                listHost.Children.Add(RowOf(e.Time, e.Level, e.Log, $"{e.Source} / {e.Id}", e.Message, false));
            if (entries.Count > 300)
                listHost.Children.Add(new TextBlock { Text = "Showing the newest 300. Export CSV to get all of them.", Foreground = B("#808080"), Margin = new Thickness(0, 6, 0, 0) });
        }

        async void Load()
        {
            status.Text = "Loading events...";
            try
            {
                entries = await Query(hours);
                status.Text = $"{entries.Count} Critical or Error events found. Only the newest 1000 are read.";
            }
            catch (Exception ex)
            {
                entries = new List<LogEntry>();
                status.Text = "Could not read the event logs: " + ex.Message;
            }
            Render();
        }

        void ExportCsv()
        {
            if (entries.Count == 0) { MessageBox.Show("There are no events to export.", "Export"); return; }
            var dlg = new SaveFileDialog
            {
                Filter = "CSV file (*.csv)|*.csv",
                FileName = $"stability-{DateTime.Now:yyyyMMdd-HHmm}.csv"
            };
            if (dlg.ShowDialog() != true) return;
            var sb = new StringBuilder("Time,Level,Log,Source,EventId,Message\r\n");
            foreach (var e in entries)
                sb.Append(string.Join(",", new[] { e.Time, e.Level, e.Log, e.Source, e.Id, e.Message }.Select(Csv))).Append("\r\n");
            File.WriteAllText(dlg.FileName, sb.ToString(), new UTF8Encoding(true));
            MessageBox.Show("Saved.", "Export");
        }

        var bar = new WrapPanel { Margin = new Thickness(0, 0, 0, 6) };
        foreach (var (text, h) in new[] { ("Last 24 hours", 24), ("Last 7 days", 168), ("Last 30 days", 720) })
        {
            var b = TweakCard.Btn(text, h == hours);
            int hh = h;
            b.Click += (_, _) =>
            {
                hours = hh;
                foreach (var (rb, rh) in rangeBtns) TweakCard.Style(rb, rh == hours);
                Load();
            };
            rangeBtns.Add((b, h));
            bar.Children.Add(b);
        }
        var refresh = TweakCard.Btn("Refresh", false);
        refresh.Click += (_, _) => Load();
        var export = TweakCard.Btn("Export CSV", false);
        export.Click += (_, _) =>
        {
            try { ExportCsv(); } catch (Exception ex) { MessageBox.Show(ex.Message, "Error"); }
        };
        bar.Children.Add(refresh);
        bar.Children.Add(export);

        root.Children.Add(bar);
        root.Children.Add(status);
        root.Children.Add(tiles);

        var scroll = new ScrollViewer
        {
            MaxHeight = 440,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
            Content = listHost
        };
        root.Children.Add(TweakCard.Card(scroll, new Thickness(0)));

        Load();
        return root;
    }
}