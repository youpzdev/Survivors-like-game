using System;

public class BossModel
{
    public bool IsActive { get; private set; }
    public float Fraction { get; private set; }

    public event Action Changed;

    public void Appear()
    {
        IsActive = true;
        Fraction = 1f;
        Changed?.Invoke();
    }

    public void SetHealth(float fraction)
    {
        Fraction = fraction;
        Changed?.Invoke();
    }

    public void Remove()
    {
        IsActive = false;
        Changed?.Invoke();
    }
}
