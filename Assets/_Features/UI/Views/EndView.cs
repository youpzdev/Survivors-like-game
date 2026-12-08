using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EndView : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private TweenPanel panel;
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text levelText;
    [SerializeField] private TMP_Text timeText;
    [SerializeField] private TMP_Text eatenText;
    [SerializeField] private Button restartButton;

    [Space(5)]
    [Header("Settings")]
    [SerializeField] private Color winColor = Color.green;
    [SerializeField] private Color loseColor = Color.red;

    public event Action RestartClicked;

    private void Awake()
    {
        restartButton.onClick.AddListener(() => RestartClicked?.Invoke());
    }

    public void Show(bool won, int level, float survived, int eaten)
    {
        int seconds = Mathf.FloorToInt(survived);

        titleText.text = won ? "Ты выжил" : "Тебя съели";
        titleText.color = won ? winColor : loseColor;
        levelText.text = level.ToString();
        timeText.text = (seconds / 60) + ":" + (seconds % 60).ToString("00");
        eatenText.text = eaten.ToString();

        panel.gameObject.SetActive(true);
        panel.Show();
    }
}
