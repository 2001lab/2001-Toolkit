namespace _2001toolkit.Core;

public abstract class Tweak
{
    public string Name { get; }
    public string Description { get; }
    public string? Note { get; init; }

    protected Tweak(string name, string description)
    {
        Name = name;
        Description = description;
    }

    public abstract bool IsApplied();
    public abstract bool HasBackup();
    public abstract void Apply();
    public abstract void Revert();
}