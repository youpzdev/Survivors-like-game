using System;
using UnityEngine;

public class BossEnemy : Enemy
{
    [Header("Volley")]
    [SerializeField] private GameConfig gameConfig;

    private IFireStrategy volley;
    private Action<Vector2> shoot;

    private float cooldown;
    private bool shifted;

    private void Awake()
    {
        volley = new RingStrategy(gameConfig.bossBullets);
        shoot = Shoot;
    }

    protected override void ResetState()
    {
        cooldown = Config.attackInterval;
        shifted = false;
    }

    protected override void Move(Vector2 toPlayer) => Step(toPlayer, Config.speed);

    protected override void Attack(Vector2 toPlayer)
    {
        cooldown -= Time.deltaTime;
        if (cooldown > 0f) return;

        cooldown = Config.attackInterval;
        shifted = !shifted;
        float angle = shifted ? 180f / gameConfig.bossBullets : 0f;
        volley.Fire(transform.position, Quaternion.Euler(0f, 0f, angle) * toPlayer.normalized, shoot);
    }

    protected override void OnDamaged() => EventBus<BossHealthChanged>.Raise(new BossHealthChanged { fraction = HealthFraction });
    protected override void OnDeath() => EventBus<BossDefeated>.Raise(new BossDefeated { position = transform.position });

    private void Shoot(Vector2 direction) => Bullets.Spawn(transform.position, direction, Config.bulletSpeed, Config.attackDamage, false);
}
