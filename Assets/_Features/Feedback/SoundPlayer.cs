using System.Collections.Generic;
using UnityEngine;

public class SoundPlayer : MonoBehaviour
{
    [Header("Clips")]
    [SerializeField] private AudioClip shot;
    [SerializeField] private AudioClip hit;
    [SerializeField] private AudioClip death;
    [SerializeField] private AudioClip hurt;
    [SerializeField] private AudioClip pickup;
    [SerializeField] private AudioClip level;
    [SerializeField] private AudioClip win;
    [SerializeField] private AudioClip lose;
    [SerializeField] private AudioClip zap;
    [SerializeField] private AudioClip boss;

    [Space(5)]
    [Header("Settings")]
    [SerializeField] [Range(0f, 1f)] private float volume = 0.5f;
    [SerializeField] [Min(0f)] private float repeatDelay = 0.06f;

    private readonly Dictionary<AudioClip, float> lastPlayed = new();

    private void OnEnable()
    {
        EventBus<ShotFired>.Subscribe(OnShotFired, this);
        EventBus<EnemyHit>.Subscribe(OnEnemyHit, this);
        EventBus<EnemyDied>.Subscribe(OnEnemyDied, this);
        EventBus<PlayerHurt>.Subscribe(OnPlayerHurt, this);
        EventBus<CrystalPicked>.Subscribe(OnCrystalPicked, this);
        EventBus<LevelGained>.Subscribe(OnLevelGained, this);
        EventBus<RunEnded>.Subscribe(OnRunEnded, this);
        EventBus<Zapped>.Subscribe(OnZapped, this);
        EventBus<BossAppeared>.Subscribe(OnBossAppeared, this);
    }

    private void OnDisable()
    {
        EventBus<ShotFired>.Unsubscribe(OnShotFired);
        EventBus<EnemyHit>.Unsubscribe(OnEnemyHit);
        EventBus<EnemyDied>.Unsubscribe(OnEnemyDied);
        EventBus<PlayerHurt>.Unsubscribe(OnPlayerHurt);
        EventBus<CrystalPicked>.Unsubscribe(OnCrystalPicked);
        EventBus<LevelGained>.Unsubscribe(OnLevelGained);
        EventBus<RunEnded>.Unsubscribe(OnRunEnded);
        EventBus<Zapped>.Unsubscribe(OnZapped);
        EventBus<BossAppeared>.Unsubscribe(OnBossAppeared);
    }

    private void OnShotFired(ShotFired evt) => PlayThrottled(shot);
    private void OnEnemyHit(EnemyHit evt) => PlayThrottled(hit);
    private void OnEnemyDied(EnemyDied evt) => PlayThrottled(death);
    private void OnPlayerHurt(PlayerHurt evt) => Audio.Play(hurt, volume);
    private void OnCrystalPicked(CrystalPicked evt) => PlayThrottled(pickup);
    private void OnLevelGained(LevelGained evt) => Audio.Play(level, volume);
    private void OnRunEnded(RunEnded evt) => Audio.Play(evt.won ? win : lose, volume);
    private void OnZapped(Zapped evt) => PlayThrottled(zap);
    private void OnBossAppeared(BossAppeared evt) => Audio.Play(boss, volume);

    private void PlayThrottled(AudioClip clip)
    {
        float now = Time.unscaledTime;
        if (lastPlayed.TryGetValue(clip, out float last) && now - last < repeatDelay) return;

        lastPlayed[clip] = now;
        Audio.Play(clip, volume);
    }
}
