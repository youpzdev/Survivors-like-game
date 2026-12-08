using System;

public class HudController : IDisposable
{
    private readonly HealthModel health;
    private readonly ExperienceModel experience;
    private readonly RunModel run;
    private readonly BossModel boss;
    private readonly HudView view;

    public HudController(HealthModel health, ExperienceModel experience, RunModel run, BossModel boss, HudView view)
    {
        this.health = health;
        this.experience = experience;
        this.run = run;
        this.boss = boss;
        this.view = view;

        health.Changed += OnHealthChanged;
        experience.Changed += OnExperienceChanged;
        run.Changed += OnRunChanged;
        boss.Changed += OnBossChanged;

        OnHealthChanged();
        OnExperienceChanged();
        OnRunChanged();
        OnBossChanged();
    }

    public void Dispose()
    {
        health.Changed -= OnHealthChanged;
        experience.Changed -= OnExperienceChanged;
        run.Changed -= OnRunChanged;
        boss.Changed -= OnBossChanged;
    }

    private void OnHealthChanged() => view.SetHealth(health.Current, health.Max);
    private void OnExperienceChanged() => view.SetExperience(experience.Current, experience.Required, experience.Level);
    private void OnRunChanged() {view.SetTime(run.TimeLeft); view.SetEaten(run.Eaten);}
    private void OnBossChanged() => view.SetBoss(boss.IsActive, boss.Fraction);
}
