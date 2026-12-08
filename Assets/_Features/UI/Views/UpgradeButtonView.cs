using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UpgradeButtonView : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Button button;
    [SerializeField] private CanvasGroup group;
    [SerializeField] private TMP_Text title;
    [SerializeField] private TMP_Text description;
    [SerializeField] private Image icon;
    [SerializeField] private Image glow;

    [Space(5)]
    [Header("Upgrades")]
    [SerializeField] private Sprite[] icons;
    [SerializeField] private Color[] colors;

    [Space(5)]
    [Header("Settings")]
    [SerializeField] [Min(0f)] private float fadeTime = 0.2f;

    public Button Button => button;

    public void Show(Upgrade upgrade, float delay)
    {
        title.text = upgrade.Title;
        description.text = upgrade.Description;
        icon.sprite = icons[(int)upgrade.Kind];
        glow.color = colors[(int)upgrade.Kind];

        group.DOKill();
        group.alpha = 0f;
        group.blocksRaycasts = false;
        group.DOFade(1f, fadeTime).SetDelay(delay).SetUpdate(true).SetLink(gameObject).OnComplete(() => group.blocksRaycasts = true);
    }
}
