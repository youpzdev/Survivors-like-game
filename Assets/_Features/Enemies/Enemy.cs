using System;
using UnityEngine;

public abstract class Enemy : MonoBehaviour, IDamageable
{
    [Header("References")]
    [SerializeField] private EnemyConfig config;
    [SerializeField] private SpriteRenderer sprite;
    [SerializeField] private SpriteAnimator animator;
    [SerializeField] private Wobble wobble;
    [SerializeField] private Eyes eyes;

    private PlayerHealth player;
    private Action<Enemy> onDeath;
    private Vector2 arenaHalfSize;

    private int health;

    protected EnemyConfig Config => config;
    protected BulletSpawner Bullets { get; private set; }
    public bool IsAlive => health > 0;
    public float Radius => config.radius;
    public float HealthFraction => Mathf.Clamp01((float)health / config.health);

    public void Spawn(PlayerHealth target, BulletSpawner bullets, Vector2 arena, Action<Enemy> died)
    {
        player = target;
        Bullets = bullets;
        onDeath = died;
        arenaHalfSize = arena;
        health = config.health;
        ResetState();
    }

    private void Update()
    {
        if (!IsAlive || Time.timeScale == 0f) return;

        Vector2 toPlayer = player.transform.position - transform.position;
        Face(toPlayer);
        Move(toPlayer);
        Attack(toPlayer);
        TouchPlayer();
    }

    public void TakeDamage(int amount)
    {
        if (!IsAlive) return;

        health -= amount;
        Flash();
        wobble.Squash();
        OnDamaged();
        EventBus<EnemyHit>.Raise(new EnemyHit { position = transform.position, damage = amount });
        if (IsAlive) return;

        EventBus<EnemyDied>.Raise(new EnemyDied { position = transform.position, experience = config.experience, color = config.color });
        OnDeath();
        onDeath(this);
    }

    protected virtual void ResetState() { }
    protected abstract void Move(Vector2 toPlayer);
    protected virtual void Attack(Vector2 toPlayer) { }
    protected virtual void OnDamaged() { }
    protected virtual void OnDeath() { }

    protected void Flash() => animator.Flash();

    protected void Step(Vector2 direction, float speed)
    {
        Vector3 position = transform.position + (Vector3)(direction.normalized * (speed * Time.deltaTime));
        position.x = Mathf.Clamp(position.x, -arenaHalfSize.x, arenaHalfSize.x);
        position.y = Mathf.Clamp(position.y, -arenaHalfSize.y, arenaHalfSize.y);
        transform.position = position;
    }

    private void Face(Vector2 toPlayer)
    {
        sprite.flipX = toPlayer.x < 0f;
        eyes.LookAt(player.transform.position);
    }

    private void TouchPlayer()
    {
        Vector2 offset = player.transform.position - transform.position;
        if (offset.sqrMagnitude <= config.contactRange * config.contactRange) player.TakeDamage(config.contactDamage);
    }
}
