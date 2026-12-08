using UnityEngine;

public class Drifter : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private Vector2 areaHalfSize = new(16f, 11f);
    [SerializeField] [Min(0f)] private float speed = 0.4f;
    [SerializeField] [Min(0f)] private float turn = 40f;

    private float heading;
    private float noiseSeed;

    private void Start()
    {
        heading = Random.Range(0f, 360f);
        noiseSeed = Random.Range(0f, 100f);
    }

    private void Update()
    {
        heading += (Mathf.PerlinNoise(noiseSeed, Time.time * 0.2f) * 2f - 1f) * turn * Time.deltaTime;

        float radians = heading * Mathf.Deg2Rad;
        Vector3 position = transform.localPosition + new Vector3(Mathf.Cos(radians), Mathf.Sin(radians)) * (speed * Time.deltaTime);
        position.x = Wrap(position.x, areaHalfSize.x);
        position.y = Wrap(position.y, areaHalfSize.y);

        transform.localPosition = position;
        transform.localRotation = Quaternion.Euler(0f, 0f, heading);
    }

    private static float Wrap(float value, float half) => Mathf.Abs(value) > half ? -Mathf.Sign(value) * half : value;
}
