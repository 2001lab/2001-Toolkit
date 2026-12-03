namespace _2001toolkit.Core;

public static class SystemTweaks
{
    public static IEnumerable<Tweak> All()
    {
        yield return new RegistryTweak(
            "Disable Fast Startup",
            "Makes Shut down a full shutdown. Can fix odd boot problems caused by leftover state from the last session.",
            new RegEntry(Hive.LocalMachine, @"SYSTEM\CurrentControlSet\Control\Session Manager\Power", "HiberbootEnabled", 0, 1));

        yield return new RegistryTweak(
            "Disable Hibernate",
            "Turns off hibernation, which also turns off Fast Startup. Frees several GB once the hibernation file is removed.",
            new RegEntry(Hive.LocalMachine, @"SYSTEM\CurrentControlSet\Control\Power", "HibernateEnabled", 0, 1))
        { Note = "Requires a restart. To delete hiberfil.sys right away, run: powercfg -h off" };

        yield return new RegistryTweak(
            "Remove Startup Delay",
            "Removes the built-in delay before startup apps launch after you sign in.",
            new RegEntry(Hive.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Explorer\Serialize", "StartupDelayInMSec", 0, null));

        yield return new RegistryTweak(
            "Disable Background Apps",
            "Stops Microsoft Store apps from running in the background. Store messaging apps may only show new messages after you open them. Desktop programs are not affected.",
            new RegEntry(Hive.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\BackgroundAccessApplications", "GlobalUserDisabled", 1, null));

        yield return new RegistryTweak(
            "Disable Notifications",
            "Turns off Windows pop-up notifications. Apps like WhatsApp and Snipping Tool need them to show alerts.",
            new RegEntry(Hive.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\PushNotifications", "ToastEnabled", 0, 1));

        yield return new RegistryTweak(
            "Reduce Diagnostic Data",
            "Sets Windows diagnostic data to the lowest level your edition allows. Home editions may still send basic data.",
            new RegEntry(Hive.LocalMachine, @"SOFTWARE\Policies\Microsoft\Windows\DataCollection", "AllowTelemetry", 0, null));
    }
}