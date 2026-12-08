using UnityEngine;

public struct EnemyHit
{
    public Vector3 position;
    public int damage;
}

public struct PlayerHurt { }

public struct ShotFired { }

public struct CrystalPicked
{
    public Vector3 position;
}

public struct LevelGained { }

public struct RunEnded
{
    public bool won;
}

public struct Zapped { }

public struct BossAppeared { }

public struct BossHealthChanged
{
    public float fraction;
}

public struct BossDefeated
{
    public Vector3 position;
}
