using System;

public class RunController : IDisposable
{
    private readonly RunModel run;
    private readonly BossModel boss;

    public RunController(RunModel run, BossModel boss)
    {
        this.run = run;
        this.boss = boss;

        EventBus<EnemyDied>.Subscribe(OnEnemyDied);
        EventBus<BossAppeared>.Subscribe(OnBossAppeared);
        EventBus<BossHealthChanged>.Subscribe(OnBossHealthChanged);
        EventBus<BossDefeated>.Subscribe(OnBossDefeated);
    }

    public void Tick(float deltaTime) => run.Tick(deltaTime);

    public void Dispose()
    {
        EventBus<EnemyDied>.Unsubscribe(OnEnemyDied);
        EventBus<BossAppeared>.Unsubscribe(OnBossAppeared);
        EventBus<BossHealthChanged>.Unsubscribe(OnBossHealthChanged);
        EventBus<BossDefeated>.Unsubscribe(OnBossDefeated);
    }

    private void OnEnemyDied(EnemyDied evt) => run.AddEaten();
    private void OnBossAppeared(BossAppeared evt) => boss.Appear();
    private void OnBossHealthChanged(BossHealthChanged evt) => boss.SetHealth(evt.fraction);
    private void OnBossDefeated(BossDefeated evt) => boss.Remove();
}
