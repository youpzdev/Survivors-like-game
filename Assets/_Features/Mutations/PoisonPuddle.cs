using UnityEngine;

public class PoisonPuddle : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private SpriteRenderer sprite;

    [Space(5)]
    [Header("Settings")]
    [SerializeField] [Min(0f)] private float radius = 0.7f;
    [SerializeField] [Min(0.01f)] private float biteInterval = 0.5f;
    [SerializeField] [Min(0.01f)] private float growTime = 0.2f;

    private EnemySpawner enemies;
    private Color color;

    private int damage;
    private float lifetime;
    private float age;
    private float timer;

    private void Awake()
    {
        color = sprite.color;
    }

    private void Update()
    {
        age += Time.deltaTime;
        timer -= Time.deltaTime;

        transform.localScale = Vector3.one * Mathf.Lerp(0.3f, 1f, age / growTime);
        sprite.color = new Color(color.r, color.g, color.b, color.a * Mathf.Clamp01((1f - age / lifetime) / 0.4f));

        if (timer <= 0f) {timer = biteInterval; enemies.DamageInRadius(transform.position, radius, damage);}
        if (age >= lifetime) Pooling.Destroy(gameObject);
    }

    public void Spawn(EnemySpawner spawner, int biteDamage, float duration)
    {
        enemies = spawner;
        damage = biteDamage;
        lifetime = duration;
        age = 0f;
        timer = biteInterval;
        sprite.color = color;
        transform.localScale = Vector3.one * 0.3f;
    }
}
