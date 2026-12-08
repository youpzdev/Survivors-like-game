using UnityEngine;

public class SpriteAnimator : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private SpriteRenderer sprite;
    [SerializeField] private Sprite[] frames;
    [SerializeField] private Sprite flashSprite;

    [Space(5)]
    [Header("Settings")]
    [SerializeField] [Min(0.01f)] private float frameTime = 0.18f;
    [SerializeField] [Min(0f)] private float flashTime = 0.08f;
    [SerializeField] [Min(0f)] private float flashPause = 0.1f;

    private float time;
    private float flashLeft;
    private float nextFlash;

    private void OnEnable()
    {
        flashLeft = 0f;
        nextFlash = 0f;
        time = Random.value;
        sprite.sprite = frames[0];
    }

    private void Update()
    {
        time += Time.deltaTime;
        flashLeft -= Time.deltaTime;
        sprite.sprite = flashLeft > 0f ? flashSprite : frames[(int)(time / frameTime) % frames.Length];
    }

    public void Flash()
    {
        if (Time.time < nextFlash) return;

        flashLeft = flashTime;
        nextFlash = Time.time + flashTime + flashPause;
    }
}
