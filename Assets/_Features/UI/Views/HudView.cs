using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HudView : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] private Image healthFill;
    [SerializeField] private Image healthTrail;
    [SerializeField] private TMP_Text healthText;

    [Space(5)]
    [Header("Progress")]
    [SerializeField] private Image experienceFill;
    [SerializeField] private TMP_Text levelText;
    [SerializeField] private RectTransform levelBadge;
    [SerializeField] private TMP_Text timeText;
    [SerializeField] private TMP_Text eatenText;
    [SerializeField] private RectTransform eatenIcon;

    [Space(5)]
    [Header("Boss")]
    [SerializeField] private GameObject bossBar;
    [SerializeField] private Image bossFill;

    [Space(5)]
    [Header("Settings")]
    [SerializeField] private Color hurryColor = Color.red;
    [SerializeField] [Min(0)] private int hurrySeconds = 10;
    [SerializeField] [Min(0f)] private float punch = 0.25f;
    [SerializeField] [Min(0f)] private float punchTime = 0.25f;
    [SerializeField] [Min(0f)] private float fillTime = 0.2f;
    [SerializeField] [Min(0f)] private float trailDelay = 0.25f;
    [SerializeField] [Min(0f)] private float trailTime = 0.4f;

    private int shownSeconds = -1;
    private int shownEaten = -1;
    private int shownLevel = 1;

    public void SetHealth(int current, int max)
    {
        float fraction = (float)current / max;
        healthText.text = current + " / " + max;
        healthFill.fillAmount = fraction;

        healthTrail.DOKill();
        if (fraction >= healthTrail.fillAmount) healthTrail.fillAmount = fraction;
        else healthTrail.DOFillAmount(fraction, trailTime).SetDelay(trailDelay).SetUpdate(true).SetLink(healthTrail.gameObject);
    }

    public void SetExperience(int current, int required, int level)
    {
        experienceFill.DOKill();
        if (level != shownLevel) {shownLevel = level; experienceFill.fillAmount = 0f; Punch(levelBadge);}

        levelText.text = level.ToString();
        experienceFill.DOFillAmount((float)current / required, fillTime).SetUpdate(true).SetLink(experienceFill.gameObject);
    }

    public void SetTime(float secondsLeft)
    {
        int seconds = Mathf.CeilToInt(secondsLeft);
        if (seconds == shownSeconds) return;

        shownSeconds = seconds;
        timeText.text = (seconds / 60) + ":" + (seconds % 60).ToString("00");
        if (seconds > hurrySeconds) return;

        timeText.color = hurryColor;
        Punch(timeText.rectTransform);
    }

    public void SetEaten(int eaten)
    {
        if (eaten == shownEaten) return;

        shownEaten = eaten;
        eatenText.text = eaten.ToString();
        if (eaten > 0) Punch(eatenIcon);
    }

    public void SetBoss(bool visible, float fraction)
    {
        bossBar.SetActive(visible);
        bossFill.fillAmount = fraction;
    }

    private void Punch(RectTransform target)
    {
        target.DOKill(true);
        target.DOPunchScale(Vector3.one * punch, punchTime).SetUpdate(true).SetLink(target.gameObject);
    }
}
