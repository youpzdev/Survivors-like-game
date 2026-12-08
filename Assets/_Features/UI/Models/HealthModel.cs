using System;

public class HealthModel
{
    public int Current { get; private set; }
    public int Max { get; }

    public event Action Changed;
    public event Action Died;

    public HealthModel(int max)
    {
        Max = max;
        Current = max;
    }

    public void Damage(int amount)
    {
        if (Current == 0) return;

        Current = Math.Max(0, Current - amount);
        Changed?.Invoke();
        if (Current == 0) Died?.Invoke();
    }

    public void Heal(int amount)
    {
        if (Current == 0) return;

        Current = Math.Min(Max, Current + amount);
        Changed?.Invoke();
    }
}
