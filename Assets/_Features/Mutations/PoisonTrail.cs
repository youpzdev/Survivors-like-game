using UnityEngine;

public class PoisonTrail : Mutation
{
    [SerializeField] private GameObject puddlePrefab;
    [SerializeField] private Transform puddleRoot;

    [Space(5)]
    [Header("Settings")]
    [SerializeField] [Min(0.1f)] private float step = 0.8f;
    [SerializeField] [Min(0)] private int prewarmCount = 24;

    [Space(5)]
    [Header("Balance")]
    [SerializeField] [Min(0)] private int baseDamage = 3;
    [SerializeField] [Min(0)] private int damagePerLevel = 2;
    [SerializeField] [Min(0.01f)] private float baseLifetime = 2f;
    [SerializeField] [Min(0f)] private float lifetimePerLevel = 0.5f;

    private Vector3 lastDrop;

    private void Awake()
    {
        Pooling.Prewarm(puddlePrefab, prewarmCount);
    }

    private void Update()
    {
        if (Level == 0 || Vector3.Distance(transform.position, lastDrop) < step) return;

        lastDrop = transform.position;
        GameObject puddle = Pooling.Instantiate(puddlePrefab, lastDrop, Quaternion.identity, puddleRoot);
        puddle.GetComponent<PoisonPuddle>().Spawn(enemies, baseDamage + damagePerLevel * Level, baseLifetime + lifetimePerLevel * Level);
    }
}
