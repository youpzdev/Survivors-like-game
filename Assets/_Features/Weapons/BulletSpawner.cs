using UnityEngine;

public class BulletSpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameConfig config;
    [SerializeField] private GameObject bulletPrefab;

    [Space(5)]
    [Header("Settings")]
    [SerializeField] [Min(0)] private int prewarmCount = 80;

    private void Awake()
    {
        Pooling.Prewarm(bulletPrefab, prewarmCount);
    }

    public void Spawn(Vector2 position, Vector2 direction, float speed, int damage, bool fromPlayer)
    {
        GameObject instance = Pooling.Instantiate(bulletPrefab, position, Quaternion.identity, transform);
        instance.GetComponent<Bullet>().Launch(direction, speed, damage, config.bulletLifetime, fromPlayer);
    }
}
