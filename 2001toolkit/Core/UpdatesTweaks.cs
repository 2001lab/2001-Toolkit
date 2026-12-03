namespace _2001toolkit.Core;

public static class UpdatesTweaks
{
    const string WU = @"SOFTWARE\Policies\Microsoft\Windows\WindowsUpdate";
    const string AU = @"SOFTWARE\Policies\Microsoft\Windows\WindowsUpdate\AU";

    public static IEnumerable<Tweak> All()
    {
        yield return new RegistryTweak(
            "Prevent Automatic Restarts",
            "Updates still install, but Windows will not restart by itself while you are signed in.",
            new RegEntry(Hive.LocalMachine, AU, "NoAutoRebootWithLoggedOnUsers", 1, null));

        yield return new RegistryTweak(
            "Notify Before Download",
            "Windows asks before downloading updates instead of downloading them automatically.",
            new RegEntry(Hive.LocalMachine, AU, "AUOptions", 2, null),
            new RegEntry(Hive.LocalMachine, AU, "NoAutoUpdate", 0, null))
        { Note = "You must install updates yourself, so do not forget them. Settings may show 'managed by your organization'." };

        yield return new RegistryTweak(
            "Block Driver Updates via Windows Update",
            "Stops Windows from replacing drivers you installed yourself, like graphics drivers.",
            new RegEntry(Hive.LocalMachine, WU, "ExcludeWUDriversInQualityUpdate", 1, null));

        yield return new RegistryTweak(
            "Defer Feature Updates (180 days)",
            "Delays big Windows version upgrades by 180 days. Security updates still install normally.",
            new RegEntry(Hive.LocalMachine, WU, "DeferFeatureUpdates", 1, null),
            new RegEntry(Hive.LocalMachine, WU, "DeferFeatureUpdatesPeriodInDays", 180, null));

        yield return new RegistryTweak(
            "Disable Delivery Optimization Sharing",
            "Stops your PC from sharing downloaded updates with other PCs. Uses less upload bandwidth.",
            new RegEntry(Hive.LocalMachine, @"SOFTWARE\Policies\Microsoft\Windows\DeliveryOptimization", "DODownloadMode", 0, null));

        yield return new RegistryTweak(
            "Download Updates over Metered Connections",
            "Allows Windows to download updates on mobile hotspots or data-limited connections.",
            new RegEntry(Hive.LocalMachine, @"SOFTWARE\Microsoft\WindowsUpdate\UX\Settings",
                "AllowAutoWindowsUpdateDownloadOverMeteredNetwork", 1, 0));

        yield return new RegistryTweak(
            "Disable Microsoft Store Auto-Updates",
            "Stops the Microsoft Store from updating apps automatically.",
            new RegEntry(Hive.LocalMachine, @"SOFTWARE\Policies\Microsoft\WindowsStore", "AutoDownload", 2, null));
    }
}