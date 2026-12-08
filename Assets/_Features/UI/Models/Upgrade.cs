using System;

public class Upgrade
{
    public UpgradeKind Kind { get; }
    public string Title { get; }
    public string Description { get; }
    public Action Apply { get; }
    public bool IsAvailable => available == null || available();

    private readonly Func<bool> available;

    public Upgrade(UpgradeKind kind, string title, string description, Action apply, Func<bool> available = null)
    {
        Kind = kind;
        Title = title;
        Description = description;
        Apply = apply;
        this.available = available;
    }
}
