using System;
using UnityEngine;

public class NearestTargetStrategy : IFireStrategy
{
    private readonly EnemySpawner enemies;

    public NearestTargetStrategy(EnemySpawner enemies)
    {
        this.enemies = enemies;
    }

    public void Fire(Vector2 origin, Vector2 facing, Action<Vector2> shoot)
    {
        if (!enemies.TryGetNearest(origin, out Vector2 position)) return;

        shoot((position - origin).normalized);
    }
}
