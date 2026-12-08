using UnityEngine;

public class TimeEffects : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] [Min(0.01f)] private float frozenScale = 0.05f;
    [SerializeField] [Min(0f)] private float killStop = 0.04f;
    [SerializeField] [Min(0f)] private float hurtStop = 0.07f;
    [SerializeField] [Min(0f)] private float bossStop = 0.18f;
    [SerializeField] [Min(0f)] private float killCooldown = 0.35f;

    private bool stopped;
    private float stopUntil;
    private float nextKillStop;

    private void OnEnable()
    {
        EventBus<EnemyDied>.Subscribe(OnEnemyDied, this);
        EventBus<PlayerHurt>.Subscribe(OnPlayerHurt, this);
        EventBus<BossDefeated>.Subscribe(OnBossDefeated, this);
    }

    private void OnDisable()
    {
        EventBus<EnemyDied>.Unsubscribe(OnEnemyDied);
        EventBus<PlayerHurt>.Unsubscribe(OnPlayerHurt);
        EventBus<BossDefeated>.Unsubscribe(OnBossDefeated);
    }

    private void Update()
    {
        if (!stopped || Time.unscaledTime < stopUntil) return;

        stopped = false;
        if (Mathf.Approximately(Time.timeScale, frozenScale)) Time.timeScale = 1f;
    }

    private void OnEnemyDied(EnemyDied evt)
    {
        if (Time.unscaledTime < nextKillStop) return;

        nextKillStop = Time.unscaledTime + killCooldown;
        Stop(killStop);
    }

    private void OnPlayerHurt(PlayerHurt evt) => Stop(hurtStop);
    private void OnBossDefeated(BossDefeated evt) => Stop(bossStop);

    private void Stop(float duration)
    {
        if (!Mathf.Approximately(Time.timeScale, 1f) && !Mathf.Approximately(Time.timeScale, frozenScale)) return;

        stopped = true;
        stopUntil = Mathf.Max(stopUntil, Time.unscaledTime + duration);
        Time.timeScale = frozenScale;
    }
}
