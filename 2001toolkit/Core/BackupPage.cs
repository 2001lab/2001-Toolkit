using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace _2001toolkit.Core;

public static class BackupPage
{
    static Brush B(string hex) => TweakCard.B(hex);

    public static UIElement Create(IEnumerable<Tweak> source, Action onChanged)
    {
        var all = source.ToList();
        var applied = all.Where(t => t.HasBackup()).ToList();
        var panel = new StackPanel();

        panel.Children.Add(new TextBlock
        {
            Text = applied.Count == 0
                ? "No changes have been made yet. Everything is at Windows defaults."
                : $"{applied.Count} tweak(s) changed by this toolkit:",
            Foreground = B("#A0A0A0"),
            Margin = new Thickness(0, 0, 0, 14)
        });

        foreach (var t in applied)
        {
            panel.Children.Add(new TextBlock
            {
                Text = "•  " + t.Name,
                Foreground = B("#E6E6E6"),
                Margin = new Thickness(8, 0, 0, 6)
            });
        }

        var buttons = new WrapPanel { Margin = new Thickness(0, 14, 0, 0) };

        if (applied.Count > 0)
        {
            var restore = TweakCard.Btn("Restore All Defaults", true);
            restore.Click += (_, _) =>
            {
                try { foreach (var t in applied) t.Revert(); }
                catch (Exception ex) { MessageBox.Show(ex.Message, "Error"); }
                onChanged();
            };
            buttons.Children.Add(restore);
        }

        var export = TweakCard.Btn("Export Configuration", false);
        export.Click += (_, _) =>
        {
            try { ConfigIO.Export(all); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Error"); }
        };
        buttons.Children.Add(export);

        var import = TweakCard.Btn("Import Configuration", false);
        import.Click += (_, _) =>
        {
            try { if (ConfigIO.Import(all)) onChanged(); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Error"); }
        };
        buttons.Children.Add(import);

        panel.Children.Add(buttons);
        return TweakCard.Card(panel, new Thickness(0));
    }
}