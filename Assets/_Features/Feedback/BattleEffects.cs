using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class BattleEffects : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ParticleSystem droplets;
    [SerializeField] private ParticleSystem sparks;
    [SerializeField] private ParticleSystem rings;
    [SerializeField] private CameraFollow cameraFollow;
    [SerializeField] private Transform player;
    [SerializeField] private GameObject stainPrefab;
    [SerializeField] private Image hurtOverlay;

    [Space(5)]
    [Header("Colors")]
    [SerializeField] private Color hitColor = Color.white;
    [SerializeField] private Color foodColor = Color.cyan;
    [SerializeField] private Color levelColor = Color.yellow;
    [SerializeField] private Color hurtColor = Color.red;
    [SerializeField] private Color bossColor = Color.magenta;

    [Space(5)]
    [Header("Overlay")]
    [SerializeField] [Range(0f, 1f)] private float hurtAlpha = 0.55f;
    [SerializeField] [Min(0f)] private float hurtTime = 0.45f;

    private void Awake()
    {
        Pooling.Prewarm(stainPrefab, 40);
    }

    private void OnEnable()
    {
        EventBus<EnemyHit>.Subscribe(OnHit, this);
        EventBus<EnemyDied>.Subscribe(OnDied, this);
        EventBus<PlayerHurt>.Subscribe(OnHurt, this);
        EventBus<CrystalPicked>.Subscribe(OnFood, this);
        EventBus<LevelGained>.Subscribe(OnLevel, this);
        EventBus<BossAppeared>.Subscribe(OnBossAppeared, this);
        EventBus<BossDefeated>.Subscribe(OnBossDefeated, this);
    }

    private void OnDisable()
    {
        EventBus<EnemyHit>.Unsubscribe(OnHit);
        EventBus<EnemyDied>.Unsubscribe(OnDied);
        EventBus<PlayerHurt>.Unsubscribe(OnHurt);
        EventBus<CrystalPicked>.Unsubscribe(OnFood);
        EventBus<LevelGained>.Unsubscribe(OnLevel);
        EventBus<BossAppeared>.Unsubscribe(OnBossAppeared);
        EventBus<BossDefeated>.Unsubscribe(OnBossDefeated);
    }

    private void OnHit(EnemyHit hit) => Burst(droplets, hit.position, hitColor, 3);
    private void OnFood(CrystalPicked food) => Burst(sparks, food.position, foodColor, 5);
    private void OnBossAppeared(BossAppeared boss) => cameraFollow.Shake(2.5f);

    private void OnDied(EnemyDied died)
    {
        Burst(droplets, died.position, died.color, 18);
        Burst(sparks, died.position, died.color, 6);
        Ring(died.position, died.color, 1.8f);
        Pooling.Instantiate(stainPrefab, died.position, Quaternion.identity, transform).GetComponent<FadeOut>().Spawn(died.color);
    }

    private void OnHurt(PlayerHurt hurt)
    {
        cameraFollow.Shake();
        Burst(droplets, player.position, hurtColor, 12);

        hurtOverlay.DOKill();
        hurtOverlay.color = new Color(hurtColor.r, hurtColor.g, hurtColor.b, hurtAlpha);
        hurtOverlay.DOFade(0f, hurtTime).SetUpdate(true).SetLink(hurtOverlay.gameObject);
    }

    private void OnLevel(LevelGained level)
    {
        Burst(sparks, player.position, levelColor, 40);
        Ring(player.position, levelColor, 5f);
    }

    private void OnBossDefeated(BossDefeated boss)
    {
        cameraFollow.Shake(3f);
        Burst(droplets, boss.position, bossColor, 120);
        Burst(sparks, boss.position, bossColor, 60);
        Ring(boss.position, bossColor, 9f);
    }

    private static void Burst(ParticleSystem system, Vector3 position, Color color, int count) => system.Emit(new ParticleSystem.EmitParams { position = position, startColor = color, applyShapeToPosition = true }, count);
    private void Ring(Vector3 position, Color color, float size) => rings.Emit(new ParticleSystem.EmitParams { position = position, startColor = color, startSize = size }, 1);
}
