namespace _2001toolkit.Core;

public static class ServicesTweaks
{
    static ChoiceTweak S(string name, string desc, string service, int def, string? note = null) =>
        new ChoiceTweak(name, desc, service, def) { Note = note };

    public static IEnumerable<Tweak> All()
    {
        var list = new List<ChoiceTweak>
        {
            S("Connected User Experiences and Telemetry (DiagTrack)", "Sends usage and diagnostic data to Microsoft. Feedback Hub may stop working.", "DiagTrack", 2, "FiveM needs this service."),
            S("WAP Push Message Routing (dmwappushservice)", "Used by work or school device management. Safe to disable on a home PC.", "dmwappushservice", 3),
            S("Diagnostic System Host (WdiSystemHost)", "Part of the Windows diagnostic system. Built-in troubleshooters stop working.", "WdiSystemHost", 3),
            S("Diagnostic Service Host (WdiServiceHost)", "Part of the Windows diagnostic system. Built-in troubleshooters stop working.", "WdiServiceHost", 3),
            S("Recommended Troubleshooting (troubleshootingsvc)", "Applies fixes recommended by Microsoft in the background. You lose automatic fix suggestions.", "troubleshootingsvc", 3),
            S("Diagnostic Execution Service (diagsvc)", "Runs Windows troubleshooting tools. Some troubleshooters will not run.", "diagsvc", 3),
            S("Windows Error Reporting (WerSvc)", "Collects crash reports and sends them to Microsoft. Apps work the same.", "WerSvc", 3),
            S("Problem Reports Support (wercplsupport)", "Powers the Problem Reports page in Control Panel. Only that page stops working.", "wercplsupport", 3),
            S("Spot Verifier (svsvc)", "Checks for disk errors in the background. You can still run chkdsk yourself.", "svsvc", 3),
            S("Graphics Performance Monitor (GraphicsPerfSvc)", "Supports GPU performance data. Task Manager GPU graphs may be less accurate on some PCs.", "GraphicsPerfSvc", 3),
            S("Data Usage Subscription Management (dusmsvc)", "Tracks how much data each app uses. Data usage in Settings stops working.", "dusmsvc", 2),
            S("Data Sharing Service (DsSvc)", "Passes data between apps. Apps that share data may lose some features.", "DsSvc", 3),
            S("Windows Insider Service (wisvc)", "Needed for Windows Insider builds. Safe to disable unless you are in the program.", "wisvc", 3),
            S("Compatibility Appraiser (InventorySvc)", "Scans your apps and sends compatibility data before Windows upgrades.", "InventorySvc", 3),
            S("Network Data Usage Monitor (Ndu)", "Tracks network use per app. Per-app usage in Task Manager stops updating.", "Ndu", 2),
            S("Retail Demo Service (RetailDemo)", "Runs the demo mode used on store display PCs. Safe to disable.", "RetailDemo", 3),
            S("Downloaded Maps Manager (MapsBroker)", "Downloads offline maps for the Maps app. Safe unless you use Maps offline.", "MapsBroker", 2),
            S("Offline Files (CscService)", "Keeps copies of network share files for offline use. Safe on a home PC.", "CscService", 3),
            S("SysMain / Superfetch (SysMain)", "Preloads apps you use often into memory. On an SSD the gain is small.", "SysMain", 2, "Keep it on if Windows is on a hard drive. FiveM needs it."),
            S("Windows AI Fabric Service (WSAIFabricSvc)", "Runs Windows AI features such as Recall and Click to Do. Safe if you do not use them.", "WSAIFabricSvc", 3),
            S("Windows MIDI Service (midisrv)", "Only needed for MIDI music hardware or music production software.", "midisrv", 3),
        };

        foreach (var t in list)
            if (t.Available) yield return t;
    }
}