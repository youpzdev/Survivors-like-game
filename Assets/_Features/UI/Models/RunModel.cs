using System;

public class RunModel
{
    public float Duration { get; }
    public float Elapsed { get; private set; }
    public int Eaten { get; private set; }
    public float TimeLeft => Math.Max(0f, Duration - Elapsed);
    public bool IsOver => Elapsed >= Duration;

    public event Action Changed;

    public RunModel(float duration)
    {
        Duration = duration;
    }

    public void Tick(float deltaTime)
    {
        Elapsed += deltaTime;
        Changed?.Invoke();
    }

    public void AddEaten()
    {
        Eaten++;
        Changed?.Invoke();
    }
}
