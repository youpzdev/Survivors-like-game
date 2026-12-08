using UnityEngine;

public class Bullet : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private SpriteRenderer sprite;

    [Space(5)]
    [Header("Settings")]
    [SerializeField] private Color playerColor = Color.yellow;
    [SerializeField] private Color enemyColor = Color.magenta;

    private Vector2 velocity;

    private int damage;
    private float lifetime;

    private bool fromPlayer;
    private bool active;

    private void Update()
    {
        transform.position += (Vector3)(velocity * Time.deltaTime);
        lifetime -= Time.deltaTime;
        if (lifetime <= 0f) Release();
    }

    public void Launch(Vector2 direction, float speed, int bulletDamage, float bulletLifetime, bool playerBullet)
    {
        velocity = direction.normalized * speed;
        damage = bulletDamage;
        lifetime = bulletLifetime;
        fromPlayer = playerBullet;
        active = true;
        sprite.color = fromPlayer ? playerColor : enemyColor;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!active || !other.TryGetComponent(out IDamageable target)) return;

        bool hitsEnemy = target is Enemy;
        if (hitsEnemy != fromPlayer) return;

        target.TakeDamage(damage);
        Release();
    }

    private void Release()
    {
        active = false;
        Pooling.Destroy(gameObject);
    }
}
