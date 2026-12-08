using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform target;

    [Space(5)]
    [Header("Shake")]
    [SerializeField] [Min(0f)] private float shakeDuration = 0.2f;
    [SerializeField] [Min(0f)] private float shakeStrength = 0.18f;

    private float shakeLeft;
    private float shakeScale;

    private void LateUpdate()
    {
        Vector3 position = new(target.position.x, target.position.y, transform.position.z);

        if (shakeLeft > 0f)
        {
            shakeLeft -= Time.unscaledDeltaTime;
            position += (Vector3)(Random.insideUnitCircle * (shakeStrength * shakeScale));
        }

        transform.position = position;
    }

    public void Shake(float scale = 1f)
    {
        shakeLeft = shakeDuration * scale;
        shakeScale = scale;
    }
}
