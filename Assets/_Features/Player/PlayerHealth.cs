using UnityEngine;

public class PlayerHealth : MonoBehaviour, IDamageable
{
    [Header("References")]
    [SerializeField] private GameConfig config;

    private float invulnerableLeft;

    public HealthModel Model { get; private set; }

    private void Awake()
    {
        Model = new HealthModel(config.playerHealth);
    }

    private void Update()
    {
        if (invulnerableLeft > 0f) invulnerableLeft -= Time.deltaTime;
    }

    public void TakeDamage(int amount)
    {
        if (invulnerableLeft > 0f) return;

        Model.Damage(amount);
        invulnerableLeft = config.invulnerabilityTime;
        EventBus<PlayerHurt>.Raise(new PlayerHurt());
    }
}
