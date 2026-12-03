using System.IO;
using System.Text.Json;

namespace _2001toolkit.Core;

public static class BackupStore
{
    static readonly string Dir = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "2001Toolkit");
    static readonly string FilePath = Path.Combine(Dir, "backup2.json");
    static readonly Dictionary<string, string?> data = Load();

    static Dictionary<string, string?> Load()
    {
        try
        {
            if (File.Exists(FilePath))
                return JsonSerializer.Deserialize<Dictionary<string, string?>>(File.ReadAllText(FilePath)) ?? new();
        }
        catch { }
        return new();
    }

    public static bool Has(string key) => data.ContainsKey(key);
    public static string? Get(string key) => data[key];

    public static void SaveOriginal(string key, string? value)
    {
        if (data.ContainsKey(key)) return;
        data[key] = value;
        Flush();
    }

    public static void Remove(string key)
    {
        data.Remove(key);
        Flush();
    }

    static void Flush()
    {
        Directory.CreateDirectory(Dir);
        File.WriteAllText(FilePath, JsonSerializer.Serialize(data));
    }
}