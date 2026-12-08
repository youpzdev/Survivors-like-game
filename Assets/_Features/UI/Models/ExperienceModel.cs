using System;

public class ExperienceModel
{
    private readonly int perLevel;

    public int Level { get; private set; } = 1;
    public int Current { get; private set; }
    public int Required { get; private set; }

    public event Action Changed;
    public event Action LeveledUp;

    public ExperienceModel(int firstLevel, int perLevel)
    {
        Required = firstLevel;
        this.perLevel = perLevel;
    }

    public void Add(int amount)
    {
        Current += amount;
        while (Current >= Required)
        {
            Current -= Required;
            Required += perLevel;
            Level++;
            LeveledUp?.Invoke();
        }

        Changed?.Invoke();
    }
}
