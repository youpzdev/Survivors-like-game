using UnityEngine;

public class CrystalSpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameConfig config;
    [SerializeField] private GameObject crystalPrefab;
    [SerializeField] private Transform player;

    [Space(5)]
    [Header("Settings")]
    [SerializeField] [Min(0)] private int prewarmCount = 60;

    private ExperienceModel experience;

    private void Awake()
    {
        Pooling.Prewarm(crystalPrefab, prewarmCount);
    }

    private void OnEnable()
    {
        EventBus<EnemyDied>.Subscribe(OnEnemyDied, this);
    }

    private void OnDisable()
    {
        EventBus<EnemyDied>.Unsubscribe(OnEnemyDied);
    }

    public void Init(ExperienceModel model) => experience = model;

    private void OnEnemyDied(EnemyDied evt)
    {
        GameObject instance = Pooling.Instantiate(crystalPrefab, evt.position, Quaternion.identity, transform);
        instance.GetComponent<ExperienceCrystal>().Spawn(player, config.pickupRadius, evt.experience, OnCollected);
    }

    private void OnCollected(ExperienceCrystal crystal)
    {
        EventBus<CrystalPicked>.Raise(new CrystalPicked { position = crystal.transform.position });
        experience.Add(crystal.Amount);
        Pooling.Destroy(crystal.gameObject);
    }
}
