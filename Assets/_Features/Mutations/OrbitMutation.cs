using UnityEngine;

public class OrbitMutation : Mutation
{
    [SerializeField] private Transform[] satellites;

    [Space(5)]
    [Header("Settings")]
    [SerializeField] [Min(0f)] private float radius = 1.6f;
    [SerializeField] private float rotationSpeed = 160f;
    [SerializeField] [Min(0.01f)] private float biteInterval = 0.25f;
    [SerializeField] [Min(0f)] private float biteRadius = 0.3f;
    [SerializeField] [Min(0)] private int damage = 6;

    private float angle;
    private float timer;

    private int Count => Mathf.Min(Level + 1, satellites.Length);

    private void Update()
    {
        if (Level == 0) return;

        angle += rotationSpeed * Time.deltaTime;
        timer -= Time.deltaTime;
        bool bite = timer <= 0f;
        if (bite) timer = biteInterval;

        for (int i = 0; i < Count; i++)
        {
            Vector3 offset = Quaternion.Euler(0f, 0f, angle + 360f * i / Count) * Vector3.right * radius;
            satellites[i].position = transform.position + offset;
            if (bite) enemies.DamageInRadius(satellites[i].position, biteRadius, damage);
        }
    }

    protected override void OnLevelUp()
    {
        for (int i = 0; i < satellites.Length; i++) satellites[i].gameObject.SetActive(i < Count);
    }
}
