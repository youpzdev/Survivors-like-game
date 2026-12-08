using UnityEngine;

public class SpikeMutation : Mutation
{
    [Header("Settings")]
    [SerializeField] [Min(0f)] private float radius = 0.75f;
    [SerializeField] [Min(0.01f)] private float biteInterval = 0.4f;
    [SerializeField] [Min(0)] private int damagePerLevel = 5;

    private float timer;

    private void Update()
    {
        if (Level == 0) return;

        timer -= Time.deltaTime;
        if (timer > 0f) return;

        timer = biteInterval;
        enemies.DamageInRadius(transform.position, radius, damagePerLevel * Level);
    }
}
