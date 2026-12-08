using System;
using UnityEngine;

public class PlayerWeapon : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameConfig config;
    [SerializeField] private BulletSpawner bullets;
    [SerializeField] private PlayerMovement movement;

    private IFireStrategy strategy;
    private Action<Vector2> shoot;

    private int damage;
    private float interval;
    private float cooldown;
    private bool fired;

    private void Awake()
    {
        damage = config.bulletDamage;
        interval = config.fireInterval;
        shoot = Shoot;
    }

    private void Update()
    {
        cooldown -= Time.deltaTime;
        if (cooldown > 0f) return;

        cooldown = interval;
        fired = false;
        strategy.Fire(transform.position, movement.Facing, shoot);
        if (fired) EventBus<ShotFired>.Raise(new ShotFired());
    }

    public bool Uses(IFireStrategy other) => strategy == other;
    public void SetStrategy(IFireStrategy next) => strategy = next;
    public void AddDamage(int amount) => damage += amount;
    public void SpeedUp(float multiplier) => interval *= multiplier;

    private void Shoot(Vector2 direction)
    {
        fired = true;
        bullets.Spawn(transform.position, direction, config.bulletSpeed, damage, true);
    }
}
