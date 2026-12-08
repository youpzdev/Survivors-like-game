using UnityEngine;

public class Wobble : MonoBehaviour
{
    [Header("Wave")]
    [SerializeField] [Min(0f)] private float amplitude = 0.06f;
    [SerializeField] [Min(0.01f)] private float period = 0.8f;

    [Space(5)]
    [Header("Squash")]
    [SerializeField] [Min(0.01f)] private float squashTime = 0.12f;
    [SerializeField] private float squashX = 1.25f;
    [SerializeField] private float squashY = 0.75f;
    [SerializeField] [Min(0f)] private float squashPause = 0.15f;

    private Vector3 baseScale;

    private float phase;
    private float squashLeft;
    private float nextSquash;

    private void Awake()
    {
        baseScale = transform.localScale;
    }

    private void OnEnable()
    {
        phase = Random.value * Mathf.PI * 2f;
        squashLeft = 0f;
        nextSquash = 0f;
        transform.localScale = baseScale;
    }

    private void Update()
    {
        float wave = Mathf.Sin(Time.time * Mathf.PI * 2f / period + phase) * amplitude;

        squashLeft = Mathf.Max(0f, squashLeft - Time.deltaTime);
        float impact = Mathf.SmoothStep(0f, 1f, squashLeft / squashTime);

        float x = (1f + wave) * Mathf.Lerp(1f, squashX, impact);
        float y = (1f - wave) * Mathf.Lerp(1f, squashY, impact);
        transform.localScale = new Vector3(baseScale.x * x, baseScale.y * y, baseScale.z);
    }

    public void Squash()
    {
        if (Time.time < nextSquash) return;

        squashLeft = squashTime;
        nextSquash = Time.time + squashTime + squashPause;
    }
}
