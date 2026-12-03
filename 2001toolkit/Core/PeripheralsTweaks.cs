namespace _2001toolkit.Core;

public static class PeripheralsTweaks
{
    public static IEnumerable<Tweak> All()
    {
        yield return new RegistryTweak(
            "Disable USB Power Saving",
            "Stops USB devices from going into low power mode. If a mouse, keyboard or headset disconnects at random, try this. Uses slightly more power.",
            new RegEntry(Hive.LocalMachine, @"SYSTEM\CurrentControlSet\Services\USB", "DisableSelectiveSuspend", 1, null))
        { Note = "Requires a restart." };

        yield return new RegistryTweak(
            "Disable Mouse Acceleration",
            "Turns off Enhance pointer precision so mouse movement is consistent, which many players prefer in games.",
            new RegEntry(Hive.CurrentUser, @"Control Panel\Mouse", "MouseSpeed", "0", "1"),
            new RegEntry(Hive.CurrentUser, @"Control Panel\Mouse", "MouseThreshold1", "0", "6"),
            new RegEntry(Hive.CurrentUser, @"Control Panel\Mouse", "MouseThreshold2", "0", "10"))
        { Note = "Takes effect after you sign out and back in." };

        yield return new RegistryTweak(
            "Disable Sticky Keys Shortcut",
            "Stops the Sticky Keys popup when you press Shift five times. Handy in games.",
            new RegEntry(Hive.CurrentUser, @"Control Panel\Accessibility\StickyKeys", "Flags", "506", "510"))
        { Note = "Takes effect after you sign out and back in." };

        yield return new RegistryTweak(
            "Disable Filter Keys Shortcut",
            "Stops the Filter Keys popup when you hold Shift for eight seconds.",
            new RegEntry(Hive.CurrentUser, @"Control Panel\Accessibility\Keyboard Response", "Flags", "122", "126"))
        { Note = "Takes effect after you sign out and back in." };

        yield return new RegistryTweak(
            "Disable Toggle Keys Shortcut",
            "Stops the Toggle Keys beep when you hold Num Lock for five seconds.",
            new RegEntry(Hive.CurrentUser, @"Control Panel\Accessibility\ToggleKeys", "Flags", "58", "62"))
        { Note = "Takes effect after you sign out and back in." };
    }
}