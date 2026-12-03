using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;

namespace _2001toolkit.Core;

public static class TroubleshootPage
{
    static async Task RunCmds(params string[] cmds)
    {
        await Task.Run(() =>
        {
            foreach (var c in cmds)
            {
                var p = Process.Start(new ProcessStartInfo("cmd.exe", "/c " + c)
                {
                    CreateNoWindow = true,
                    UseShellExecute = false
                });
                p?.WaitForExit();
            }
        });
    }

    static UIElement Item(string title, string desc, string button, Func<Task> action)
    {
        var panel = new StackPanel();
        panel.Children.Add(new TextBlock
        {
            Text = title,
            FontSize = 15,
            FontWeight = FontWeights.SemiBold,
            Foreground = TweakCard.B("#F0F0F0")
        });
        panel.Children.Add(new TextBlock
        {
            Text = desc,
            TextWrapping = TextWrapping.Wrap,
            Foreground = TweakCard.B("#9A9A9A"),
            Margin = new Thickness(0, 8, 0, 12)
        });
        var b = TweakCard.Btn(button, false);
        b.HorizontalAlignment = HorizontalAlignment.Left;
        b.Click += async (_, _) =>
        {
            try { await action(); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Error"); }
        };
        panel.Children.Add(b);
        return TweakCard.Card(panel, new Thickness(0, 0, 0, 14));
    }

    static bool Confirm(string text) =>
        MessageBox.Show(text, "Confirm", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;

    public static UIElement Create()
    {
        var root = new StackPanel();

        root.Children.Add(Item(
            "Network Reset (Low Internet Speed Fix)",
            "Resets Winsock and TCP/IP and flushes the DNS cache. Try this if your internet is slow or not working. The PC restarts automatically.",
            "Reset Network & Reboot",
            async () =>
            {
                if (!Confirm("Reset the network and restart the PC? Save your work first.")) return;
                await RunCmds("netsh winsock reset", "netsh int ip reset", "ipconfig /flushdns", "shutdown /r /t 10");
            }));

        root.Children.Add(Item(
            "Fix Windows Time Sync",
            "Repairs the Windows Time service and syncs your clock with internet time servers. Use this if your clock is wrong.",
            "Fix Time Sync",
            async () =>
            {
                await RunCmds("net stop w32time", "w32tm /unregister", "w32tm /register", "net start w32time", "w32tm /resync");
                MessageBox.Show("Time sync repaired.", "Done");
            }));

        root.Children.Add(Item(
            "Reboot to BIOS / UEFI",
            "Restarts the PC right away into your BIOS/UEFI settings. Save your work first.",
            "Reboot to BIOS Now",
            async () =>
            {
                if (!Confirm("Restart now into BIOS/UEFI?")) return;
                await RunCmds("shutdown /r /fw /t 0");
            }));

        return root;
    }
}