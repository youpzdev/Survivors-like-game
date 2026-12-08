using UnityEngine;

public class DamageNumbers : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject numberPrefab;

    [Space(5)]
    [Header("Settings")]
    [SerializeField] private Color color = Color.white;
    [SerializeField] [Min(0f)] private float size = 3f;
    [SerializeField] [Min(0f)] private float spread = 0.3f;
    [SerializeField] [Min(1)] private int maxPerSecond = 40;

    private int spawned;
    private float windowStart;

    private void Awake()
    {
        Pooling.Prewarm(numberPrefab, maxPerSecond);
    }

    private void OnEnable()
    {
        EventBus<EnemyHit>.Subscribe(OnHit, this);
    }

    private void OnDisable()
    {
        EventBus<EnemyHit>.Unsubscribe(OnHit);
    }

    private void OnHit(EnemyHit hit)
    {
        if (Time.time - windowStart >= 1f) {windowStart = Time.time; spawned = 0;}
        if (spawned >= maxPerSecond) return;

        spawned++;
        Vector3 offset = Random.insideUnitCircle * spread;
        GameObject instance = Pooling.Instantiate(numberPrefab, hit.position + offset, Quaternion.identity, transform);
        instance.GetComponent<DamageNumber>().Spawn(hit.damage, color, size);
    }
}
