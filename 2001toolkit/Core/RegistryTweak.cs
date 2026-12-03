using System.Globalization;
using Microsoft.Win32;

namespace _2001toolkit.Core;

public enum Hive { CurrentUser, LocalMachine }

// ApplyValue / DefaultValue: int (DWord) or string. DefaultValue null = value does not exist by default.
public record RegEntry(Hive Hive, string SubKey, string ValueName, object ApplyValue, object? DefaultValue);

static class Reg
{
    static RegistryKey Root(Hive h) => h == Hive.CurrentUser ? Registry.CurrentUser : Registry.LocalMachine;
    public static string Id(RegEntry e) => $"{e.Hive}\\{e.SubKey}\\{e.ValueName}";

    public static object? Read(RegEntry e)
    {
        using var k = Root(e.Hive).OpenSubKey(e.SubKey);
        return k?.GetValue(e.ValueName);
    }

    public static void Write(RegEntry e, object? v)
    {
        if (v == null)
        {
            using var k = Root(e.Hive).OpenSubKey(e.SubKey, true);
            k?.DeleteValue(e.ValueName, false);
            return;
        }
        using var key = Root(e.Hive).CreateSubKey(e.SubKey);
        if (v is int i) key.SetValue(e.ValueName, i, RegistryValueKind.DWord);
        else key.SetValue(e.ValueName, v.ToString()!, RegistryValueKind.String);
    }

    public static string? Encode(object? v) => v switch
    {
        null => null,
        int i => "D|" + i.ToString(CultureInfo.InvariantCulture),
        _ => "S|" + v
    };

    public static object? Decode(string? s)
    {
        if (s == null) return null;
        return s[0] == 'D' ? int.Parse(s[2..], CultureInfo.InvariantCulture) : s[2..];
    }
}

public class RegistryTweak : Tweak
{
    readonly RegEntry[] entries;

    public RegistryTweak(string name, string description, params RegEntry[] entries)
        : base(name, description)
    {
        this.entries = entries;
    }

    public override bool IsApplied() => entries.All(e => Equals(Reg.Read(e), e.ApplyValue));
    public override bool HasBackup() => entries.Any(e => BackupStore.Has(Reg.Id(e)));

    public override void Apply()
    {
        foreach (var e in entries)
        {
            BackupStore.SaveOriginal(Reg.Id(e), Reg.Encode(Reg.Read(e)));
            Reg.Write(e, e.ApplyValue);
        }
    }

    public override void Revert()
    {
        foreach (var e in entries)
        {
            var id = Reg.Id(e);
            if (BackupStore.Has(id))
            {
                Reg.Write(e, Reg.Decode(BackupStore.Get(id)));
                BackupStore.Remove(id);
            }
            else if (Equals(Reg.Read(e), e.ApplyValue))
            {
                Reg.Write(e, e.DefaultValue);
            }
        }
    }
}

public record Choice(string Label, int Value);

// Service start type: Automatic (2), Manual (3), Disabled (4)
public class ChoiceTweak : Tweak
{
    public static readonly Choice[] Options =
    {
        new("Automatic", 2), new("Manual", 3), new("Disabled", 4)
    };

    readonly RegEntry entry;
    readonly int def;

    public ChoiceTweak(string name, string description, string service, int defaultStart)
        : base(name, description)
    {
        def = defaultStart;
        entry = new RegEntry(Hive.LocalMachine, @"SYSTEM\CurrentControlSet\Services\" + service, "Start", 4, defaultStart);
    }

    public bool Available
    {
        get
        {
            using var k = Registry.LocalMachine.OpenSubKey(entry.SubKey);
            return k != null;
        }
    }

    public int Current() => Reg.Read(entry) is int i ? i : def;
    public static string LabelOf(int v) => Options.FirstOrDefault(o => o.Value == v)?.Label ?? "Other";

    public void Select(int v)
    {
        if (!Available) throw new InvalidOperationException("This service does not exist on this PC.");
        BackupStore.SaveOriginal(Reg.Id(entry), Reg.Encode(Reg.Read(entry)));
        Reg.Write(entry, v);
    }

    public override bool IsApplied() => Current() == 4;
    public override bool HasBackup() => BackupStore.Has(Reg.Id(entry));
    public override void Apply() => Select(4);

    public override void Revert()
    {
        var id = Reg.Id(entry);
        if (!BackupStore.Has(id)) return;
        Reg.Write(entry, Reg.Decode(BackupStore.Get(id)));
        BackupStore.Remove(id);
    }
}