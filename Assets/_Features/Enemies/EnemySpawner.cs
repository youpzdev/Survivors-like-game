using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameConfig config;
    [SerializeField] private PlayerHealth player;
    [SerializeField] private BulletSpawner bullets;

    [Space(5)]
    [Header("Prefabs")]
    [SerializeField] private GameObject chaserPrefab;
    [SerializeField] private GameObject shooterPrefab;
    [SerializeField] private GameObject dasherPrefab;
    [SerializeField] private GameObject bossPrefab;

    [Space(5)]
    [Header("Settings")]
    [SerializeField] [Min(0)] private int prewarmCount = 30;

    private readonly List<Enemy> alive = new();

    private float elapsed;
    private float spawnTimer;
    private bool bossSpawned;

    private void Awake()
    {
        Pooling.Prewarm(chaserPrefab, prewarmCount);
        Pooling.Prewarm(shooterPrefab, prewarmCount);
        Pooling.Prewarm(dasherPrefab, prewarmCount);
    }

    private void OnEnable()
    {
        EventBus<BossDefeated>.Subscribe(OnBossDefeated, this);
    }

    private void OnDisable()
    {
        EventBus<BossDefeated>.Unsubscribe(OnBossDefeated);
    }

    private void Update()
    {
        elapsed += Time.deltaTime;
        if (!bossSpawned && elapsed >= config.bossTime) SpawnBoss();

        spawnTimer -= Time.deltaTime;
        if (spawnTimer > 0f) return;

        spawnTimer = Mathf.Lerp(config.spawnInterval, config.minSpawnInterval, elapsed / config.runDuration);
        if (alive.Count < config.maxEnemies) Spawn(PickPrefab(), PickPosition());
    }

    public bool TryGetNearest(Vector2 from, out Vector2 position)
    {
        position = Vector2.zero;
        float best = float.MaxValue;

        foreach (Enemy enemy in alive)
        {
            float distance = SqrDistance(enemy, from);
            if (distance < best) {best = distance; position = enemy.transform.position;}
        }

        return alive.Count > 0;
    }

    public void CollectNearest(Vector2 from, float range, int count, List<Enemy> result)
    {
        result.Clear();
        foreach (Enemy enemy in alive)
        {
            if (SqrDistance(enemy, from) <= range * range) result.Add(enemy);
        }

        result.Sort((a, b) => SqrDistance(a, from).CompareTo(SqrDistance(b, from)));
        if (result.Count > count) result.RemoveRange(count, result.Count - count);
    }

    public void DamageInRadius(Vector2 center, float radius, int damage)
    {
        for (int i = alive.Count - 1; i >= 0; i--)
        {
            float reach = radius + alive[i].Radius;
            if (SqrDistance(alive[i], center) <= reach * reach) alive[i].TakeDamage(damage);
        }
    }

    private static float SqrDistance(Enemy enemy, Vector2 point) => Vector2.SqrMagnitude((Vector2)enemy.transform.position - point);

    private void SpawnBoss()
    {
        bossSpawned = true;
        Spawn(bossPrefab, PickPosition());
        EventBus<BossAppeared>.Raise(new BossAppeared());
    }

    private void OnBossDefeated(BossDefeated evt)
    {
        for (int i = 0; i < config.bossChildren; i++)
        {
            Vector2 offset = Quaternion.Euler(0f, 0f, 360f * i / config.bossChildren) * Vector2.right;
            Spawn(chaserPrefab, ClampToArena((Vector2)evt.position + offset * 1.8f));
        }
    }

    private void Spawn(GameObject prefab, Vector2 position)
    {
        Enemy enemy = Pooling.Instantiate(prefab, position, Quaternion.identity, transform).GetComponent<Enemy>();
        enemy.Spawn(player, bullets, config.arenaHalfSize, Remove);
        alive.Add(enemy);
    }

    private void Remove(Enemy enemy)
    {
        alive.Remove(enemy);
        Pooling.Destroy(enemy.gameObject);
    }

    private GameObject PickPrefab()
    {
        int shooterWeight = elapsed >= config.shooterUnlockTime ? config.shooterWeight : 0;
        int dasherWeight = elapsed >= config.dasherUnlockTime ? config.dasherWeight : 0;

        int roll = Random.Range(0, config.chaserWeight + shooterWeight + dasherWeight);
        if (roll < config.chaserWeight) return chaserPrefab;
        if (roll < config.chaserWeight + shooterWeight) return shooterPrefab;

        return dasherPrefab;
    }

    private Vector2 PickPosition()
    {
        Vector2 playerPosition = player.transform.position;
        Vector2 offset = Random.insideUnitCircle.normalized * config.spawnDistance;

        Vector2 position = ClampToArena(playerPosition + offset);
        if (Vector2.Distance(position, playerPosition) < config.spawnDistance * 0.5f) position = ClampToArena(playerPosition - offset);

        return position;
    }

    private Vector2 ClampToArena(Vector2 point)
    {
        float x = Mathf.Clamp(point.x, -config.arenaHalfSize.x, config.arenaHalfSize.x);
        float y = Mathf.Clamp(point.y, -config.arenaHalfSize.y, config.arenaHalfSize.y);

        return new Vector2(x, y);
    }
}
