using System;
using UnityEngine;

public class EndController : IDisposable
{
    private readonly EndView view;
    private readonly Action restart;

    private bool restarted;

    public EndController(EndView view, Action restart)
    {
        this.view = view;
        this.restart = restart;

        view.RestartClicked += OnRestartClicked;
    }

    public void Dispose()
    {
        view.RestartClicked -= OnRestartClicked;
    }

    public void Finish(bool won, int level, float survived, int eaten)
    {
        Time.timeScale = 0f;
        view.Show(won, level, survived, eaten);
    }

    private void OnRestartClicked()
    {
        if (restarted) return;

        restarted = true;
        restart();
    }
}
