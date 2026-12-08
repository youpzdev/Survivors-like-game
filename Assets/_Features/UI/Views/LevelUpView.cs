using System;
using UnityEngine;

public class LevelUpView : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private TweenPanel panel;
    [SerializeField] private UpgradeButtonView[] buttons;

    [Space(5)]
    [Header("Settings")]
    [SerializeField] [Min(0f)] private float cardDelay = 0.08f;

    public event Action<int> Chosen;

    private void Awake()
    {
        for (int i = 0; i < buttons.Length; i++)
        {
            int index = i;
            buttons[i].Button.onClick.AddListener(() => Chosen?.Invoke(index));
        }
    }

    public void Show(Upgrade[] options)
    {
        panel.gameObject.SetActive(false);
        panel.gameObject.SetActive(true);
        panel.Show();

        for (int i = 0; i < buttons.Length; i++) buttons[i].Show(options[i], cardDelay * (i + 1));
    }

    public void Hide() => panel.gameObject.SetActive(false);
}
