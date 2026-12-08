using TMPro;
using UnityEngine;

public class DamageNumber : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private TMP_Text label;

    [Space(5)]
    [Header("Settings")]
    [SerializeField] [Min(0f)] private float riseDistance = 0.8f;
    [SerializeField] [Min(0.01f)] private float lifetime = 0.5f;

    private Color color;
    private Vector3 startPosition;

    private float elapsed;

    private void Update()
    {
        elapsed += Time.deltaTime;
        float progress = Mathf.Clamp01(elapsed / lifetime);

        transform.position = startPosition + Vector3.up * (riseDistance * progress);
        label.alpha = color.a * (1f - Mathf.Clamp01(progress * 2f - 1f));

        if (elapsed >= lifetime) Pooling.Destroy(gameObject);
    }

    public void Spawn(int amount, Color tint, float size)
    {
        color = tint;
        label.text = amount.ToString();
        label.fontSize = size;
        label.color = tint;
        startPosition = transform.position;
        elapsed = 0f;
    }
}
