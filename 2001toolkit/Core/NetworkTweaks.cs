using Microsoft.Win32;

namespace _2001toolkit.Core;

public static class NetworkTweaks
{
    const string Ifaces = @"SYSTEM\CurrentControlSet\Services\Tcpip\Parameters\Interfaces\";

    static RegistryTweak? Nagle()
    {
        var entries = new List<RegEntry>();
        using var k = Registry.LocalMachine.OpenSubKey(Ifaces);
        if (k == null) return null;
        foreach (var n in k.GetSubKeyNames())
        {
            entries.Add(new RegEntry(Hive.LocalMachine, Ifaces + n, "TcpAckFrequency", 1, null));
            entries.Add(new RegEntry(Hive.LocalMachine, Ifaces + n, "TCPNoDelay", 1, null));
        }
        if (entries.Count == 0) return null;
        return new RegistryTweak(
            "Disable Nagle's Algorithm",
            "Windows groups small network packets before sending them. Disabling this can lower delay in online games that rely on it, at the cost of slightly more traffic. Many games already turn it off themselves.",
            entries.ToArray())
        { Note = "Applies to all network adapters. Requires a restart." };
    }

    public static IEnumerable<Tweak> All()
    {
        yield return new RegistryTweak(
            "Disable Network Throttling",
            "While media is playing, Windows limits how fast other network traffic is handled. Turning it off can help some online games but may cause latency spikes on some PCs, so test both.",
            new RegEntry(Hive.LocalMachine,
                @"SOFTWARE\Microsoft\Windows NT\CurrentVersion\Multimedia\SystemProfile",
                "NetworkThrottlingIndex", -1, 10));

        var nagle = Nagle();
        if (nagle != null) yield return nagle;
    }
}