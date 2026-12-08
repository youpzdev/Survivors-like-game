using UnityEngine;

public class PlayerBody : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameConfig config;
    [SerializeField] private PlayerMovement movement;
    [SerializeField] private EnemySpawner enemies;
    [SerializeField] private Transform visuals;
    [SerializeField] private Transform heading;
    [SerializeField] private SpriteRenderer sprite;
    [SerializeField] private Wobble wobble;
    [SerializeField] private Eyes eyes;

    [Space(5)]
    [Header("Organs")]
    [SerializeField] private GameObject[] flagella;
    [SerializeField] private GameObject[] horns;
    [SerializeField] private GameObject[] glands;
    [SerializeField] private GameObject[] sacs;
    [SerializeField] private GameObject[] antennae;
    [SerializeField] private GameObject[] spikes;
    [SerializeField] private GameObject[] vacuoles;
    [SerializeField] private GameObject thirdEye;
    [SerializeField] private GameObject tripleSnout;
    [SerializeField] private GameObject pores;

    [Space(5)]
    [Header("Settings")]
    [SerializeField] [Min(0f)] private float growthPerLevel = 0.03f;
    [SerializeField] [Min(0)] private int maxGrowthLevels = 12;
    [SerializeField] [Min(0f)] private float turnSpeed = 540f;
    [SerializeField] private Color hurtColor = new(1f, 0.45f, 0.45f);

    private float tintLeft;

    private void OnEnable()
    {
        EventBus<PlayerHurt>.Subscribe(OnHurt, this);
    }

    private void OnDisable()
    {
        EventBus<PlayerHurt>.Unsubscribe(OnHurt);
    }

    private void Update()
    {
        Turn();
        Look();

        if (tintLeft <= 0f) return;

        tintLeft -= Time.deltaTime;
        if (tintLeft <= 0f) sprite.color = Color.white;
    }

    public void Grow(int level)
    {
        visuals.localScale = Vector3.one * (1f + Mathf.Min(level - 1, maxGrowthLevels) * growthPerLevel);
        wobble.Squash();
    }

    public void Evolve(UpgradeKind kind)
    {
        switch (kind)
        {
            case UpgradeKind.Aim: SetWeaponOrgan(thirdEye); break;
            case UpgradeKind.Spread: SetWeaponOrgan(tripleSnout); break;
            case UpgradeKind.Ring: SetWeaponOrgan(pores); break;
            case UpgradeKind.Damage: ShowNext(horns, 1); break;
            case UpgradeKind.Rate: ShowNext(glands, 1); break;
            case UpgradeKind.Speed: ShowNext(flagella, 1); break;
            case UpgradeKind.Heal: ShowNext(vacuoles, 1); break;
            case UpgradeKind.Poison: ShowNext(sacs, 1); break;
            case UpgradeKind.Electric: ShowNext(antennae, 1); break;
            case UpgradeKind.Spikes: ShowNext(spikes, 4); break;
        }

        wobble.Squash();
    }

    private void Turn()
    {
        float angle = Mathf.Atan2(movement.Facing.y, movement.Facing.x) * Mathf.Rad2Deg;
        heading.rotation = Quaternion.RotateTowards(heading.rotation, Quaternion.Euler(0f, 0f, angle), turnSpeed * Time.deltaTime);
    }

    private void Look()
    {
        Vector2 position = transform.position;
        eyes.LookAt(enemies.TryGetNearest(position, out Vector2 target) ? target : position + movement.Facing * 3f);
    }

    private void OnHurt(PlayerHurt evt)
    {
        tintLeft = config.invulnerabilityTime;
        sprite.color = hurtColor;
        wobble.Squash();
    }

    private void SetWeaponOrgan(GameObject organ)
    {
        thirdEye.SetActive(organ == thirdEye);
        tripleSnout.SetActive(organ == tripleSnout);
        pores.SetActive(organ == pores);
    }

    private static void ShowNext(GameObject[] organs, int amount)
    {
        foreach (GameObject organ in organs)
        {
            if (amount == 0) return;
            if (organ.activeSelf) continue;

            organ.SetActive(true);
            amount--;
        }
    }
}
