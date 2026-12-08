using UnityEngine;

public class FadeOut : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private SpriteRenderer sprite;

    [Space(5)]
    [Header("Settings")]
    [SerializeField] [Min(0.01f)] private float lifetime = 2.5f;
    [SerializeField] [Range(0f, 1f)] private float startAlpha = 0.45f;
    [SerializeField] [Min(0f)] private float startScale = 0.5f;
    [SerializeField] [Min(0.01f)] private float growTime = 0.15f;

    private Color color;
    private float elapsed;

    private void Update()
    {
        elapsed += Time.deltaTime;
        transform.localScale = Vector3.one * Mathf.Lerp(startScale, 1f, elapsed / growTime);
        color.a = Mathf.Lerp(startAlpha, 0f, elapsed / lifetime);
        sprite.color = color;

        if (elapsed >= lifetime) Pooling.Destroy(gameObject);
    }

    public void Spawn(Color tint)
    {
        color = tint;
        color.a = startAlpha;
        sprite.color = color;
        transform.rotation = Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));
        transform.localScale = Vector3.one * startScale;
        elapsed = 0f;
    }
}
