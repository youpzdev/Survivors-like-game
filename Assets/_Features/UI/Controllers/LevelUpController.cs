using System;
using DG.Tweening;
using UnityEngine;

public class LevelUpController : IDisposable
{
    private const int OptionsCount = 3;
    private const float SlowTimeScale = 0.2f;
    private const float SlowDuration = 0.35f;

    private readonly ExperienceModel experience;
    private readonly LevelUpView view;
    private readonly Upgrade[] pool;

    private Upgrade[] options;
    private Tween opening;
    private int pending;
    private bool choosing;
    private bool opened;

    public LevelUpController(ExperienceModel experience, LevelUpView view, Upgrade[] pool)
    {
        this.experience = experience;
        this.view = view;
        this.pool = pool;

        experience.LeveledUp += OnLeveledUp;
        view.Chosen += OnChosen;
    }

    public void Dispose()
    {
        opening?.Kill();
        experience.LeveledUp -= OnLeveledUp;
        view.Chosen -= OnChosen;
    }

    public void Close()
    {
        opening?.Kill();
        pending = 0;
        if (!choosing) return;

        choosing = false;
        opened = false;
        view.Hide();
    }

    private void OnLeveledUp()
    {
        pending++;
        if (choosing) return;

        choosing = true;
        Time.timeScale = SlowTimeScale;
        opening = DOVirtual.DelayedCall(SlowDuration, Open, true);
    }

    private void Open()
    {
        opened = true;
        Time.timeScale = 0f;
        ShowOptions();
    }

    private void OnChosen(int index)
    {
        if (!opened) return;

        options[index].Apply();
        pending--;

        if (pending > 0)
        {
            ShowOptions();
            return;
        }

        choosing = false;
        opened = false;
        view.Hide();
        Time.timeScale = 1f;
    }

    private void ShowOptions()
    {
        options = PickOptions();
        view.Show(options);
    }

    private Upgrade[] PickOptions()
    {
        Upgrade[] copy = Array.FindAll(pool, upgrade => upgrade.IsAvailable);
        Upgrade[] result = new Upgrade[OptionsCount];

        for (int i = 0; i < OptionsCount; i++)
        {
            int j = UnityEngine.Random.Range(i, copy.Length);
            (copy[i], copy[j]) = (copy[j], copy[i]);
            result[i] = copy[i];
        }

        return result;
    }
}
