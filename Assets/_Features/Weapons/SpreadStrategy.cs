using System;
using UnityEngine;

public class SpreadStrategy : IFireStrategy
{
    private readonly int count;
    private readonly float angleStep;

    public SpreadStrategy(int count, float angleStep)
    {
        this.count = count;
        this.angleStep = angleStep;
    }

    public void Fire(Vector2 origin, Vector2 facing, Action<Vector2> shoot)
    {
        float firstAngle = -angleStep * (count - 1) / 2f;
        for (int i = 0; i < count; i++) shoot(Quaternion.Euler(0f, 0f, firstAngle + angleStep * i) * facing);
    }
}
