using System;
using UnityEngine;

public class RingStrategy : IFireStrategy
{
    private readonly int count;

    public RingStrategy(int count)
    {
        this.count = count;
    }

    public void Fire(Vector2 origin, Vector2 facing, Action<Vector2> shoot)
    {
        float step = 360f / count;
        for (int i = 0; i < count; i++) shoot(Quaternion.Euler(0f, 0f, step * i) * facing);
    }
}
