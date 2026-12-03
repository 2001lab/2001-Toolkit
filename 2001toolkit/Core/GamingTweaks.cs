namespace _2001toolkit.Core;

public static class GamingTweaks
{
    const string Mm = @"SOFTWARE\Microsoft\Windows NT\CurrentVersion\Multimedia\SystemProfile";

    public static IEnumerable<Tweak> All()
    {
        yield return new RegistryTweak(
            "Disable Game Bar & Background Recording",
            "Turns off Game Bar and background game recording to reduce background load.",
            new RegEntry(Hive.CurrentUser, @"System\GameConfigStore", "GameDVR_Enabled", 0, 1),
            new RegEntry(Hive.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\GameDVR", "AppCaptureEnabled", 0, 1),
            new RegEntry(Hive.CurrentUser, @"Software\Microsoft\GameBar", "UseNexusForGameBarEnabled", 0, 1));

        yield return new RegistryTweak(
            "Disable Game Mode",
            "Game Mode is on by default and helps most games. Turn it off only if a game stutters with it.",
            new RegEntry(Hive.CurrentUser, @"Software\Microsoft\GameBar", "AutoGameModeEnabled", 0, 1));

        yield return new RegistryTweak(
            "Hardware-Accelerated GPU Scheduling (HAGS)",
            "Lets the GPU manage its own scheduling. Required for DLSS Frame Generation. Needs a supported driver.",
            new RegEntry(Hive.LocalMachine, @"SYSTEM\CurrentControlSet\Control\GraphicsDrivers", "HwSchMode", 2, null))
        { Note = "Requires a restart." };

        yield return new RegistryTweak(
            "Windowed Game Optimizations & VRR",
            "Lets windowed and borderless games use a faster presentation path, which can lower input delay. Also enables VRR in those modes.",
            new RegEntry(Hive.CurrentUser, @"Software\Microsoft\DirectX\UserGpuPreferences", "DirectXUserGlobalSettings",
                "SwapEffectUpgradeEnable=1;VRROptimizeEnable=1;", null))
        { Note = "Replaces your current DirectX graphics setting string. Restore Default puts the old one back." };

        yield return new RegistryTweak(
            "Disable Multiplane Overlay (MPO)",
            "Fixes flickering or stutter on some PCs. Disable it only if you see those problems.",
            new RegEntry(Hive.LocalMachine, @"SOFTWARE\Microsoft\Windows\Dwm", "OverlayTestMode", 5, null))
        { Note = "Requires a restart." };

        yield return new RegistryTweak(
            "System Responsiveness for Games",
            "Windows keeps 20 percent of CPU time for background tasks. Lowering it to 10 gives more to games. Only affects apps that use the multimedia scheduler, so results vary.",
            new RegEntry(Hive.LocalMachine, Mm, "SystemResponsiveness", 10, 20));

        yield return new RegistryTweak(
            "CPU Priority for Gaming",
            "Raises the CPU priority Windows gives to games from 2 to 6. Only games that use the multimedia scheduler are affected.",
            new RegEntry(Hive.LocalMachine, Mm + @"\Tasks\Games", "Priority", 6, 2));

        yield return new RegistryTweak(
            "High Scheduling Category for Gaming",
            "Puts multimedia-scheduler games into the High priority group. Most games do not use it. Can help or hurt, so test it.",
            new RegEntry(Hive.LocalMachine, Mm + @"\Tasks\Games", "Scheduling Category", "High", "Medium"));
    }
}