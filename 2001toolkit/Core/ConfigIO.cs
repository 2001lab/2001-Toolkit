using System.IO;
using System.Text.Json;
using System.Windows;
using Microsoft.Win32;

namespace _2001toolkit.Core;

public record SavedTweak(string Name, string Kind, int? Value);
public record SavedConfig(int Version, string Created, List<SavedTweak> Tweaks);

public static class ConfigIO
{
    static readonly JsonSerializerOptions Opt = new() { WriteIndented = true };

    public static void Export(IEnumerable<Tweak> all)
    {
        var items = new List<SavedTweak>();
        foreach (var t in all.Where(x => x.HasBackup()))
        {
            if (t is ChoiceTweak c) items.Add(new SavedTweak(t.Name, "choice", c.Current()));
            else items.Add(new SavedTweak(t.Name, "apply", null));
        }

        if (items.Count == 0)
        {
            MessageBox.Show("No changes to export yet.", "Export");
            return;
        }

        var dlg = new SaveFileDialog
        {
            Filter = "2001 Toolkit config (*.json)|*.json",
            FileName = $"2001toolkit-config-{DateTime.Now:yyyyMMdd}.json"
        };
        if (dlg.ShowDialog() != true) return;

        var cfg = new SavedConfig(1, DateTime.Now.ToString("s"), items);
        File.WriteAllText(dlg.FileName, JsonSerializer.Serialize(cfg, Opt));
        MessageBox.Show($"Exported {items.Count} setting(s).", "Export");
    }

    public static bool Import(IEnumerable<Tweak> all)
    {
        var dlg = new OpenFileDialog { Filter = "2001 Toolkit config (*.json)|*.json" };
        if (dlg.ShowDialog() != true) return false;

        SavedConfig? cfg;
        try { cfg = JsonSerializer.Deserialize<SavedConfig>(File.ReadAllText(dlg.FileName)); }
        catch { MessageBox.Show("This file is not a valid config.", "Import"); return false; }

        if (cfg?.Tweaks == null || cfg.Tweaks.Count == 0)
        {
            MessageBox.Show("This file has no settings.", "Import");
            return false;
        }

        if (MessageBox.Show($"Apply {cfg.Tweaks.Count} setting(s) from this file?", "Import",
                MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
            return false;

        var map = all.GroupBy(t => t.Name).ToDictionary(g => g.Key, g => g.First());
        int ok = 0, skipped = 0;

        foreach (var s in cfg.Tweaks)
        {
            if (!map.TryGetValue(s.Name, out var t)) { skipped++; continue; }
            try
            {
                if (s.Kind == "choice" && t is ChoiceTweak c && s.Value is int v && v >= 2 && v <= 4)
                    c.Select(v);
                else if (s.Kind == "apply" && t is not ChoiceTweak)
                    t.Apply();
                else { skipped++; continue; }
                ok++;
            }
            catch { skipped++; }
        }

        MessageBox.Show($"Applied {ok}. Skipped {skipped} (not available on this PC).", "Import");
        return true;
    }
}