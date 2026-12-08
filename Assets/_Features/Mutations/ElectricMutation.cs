using System.Collections.Generic;
using UnityEngine;

public class ElectricMutation : Mutation
{
    [SerializeField] private LineRenderer[] arcs;

    [Space(5)]
    [Header("Settings")]
    [SerializeField] [Min(0f)] private float range = 6f;
    [SerializeField] [Min(0.01f)] private float arcTime = 0.12f;
    [SerializeField] [Min(2)] private int points = 8;
    [SerializeField] [Min(0f)] private float jitter = 0.25f;

    [Space(5)]
    [Header("Balance")]
    [SerializeField] [Min(0f)] private float baseCooldown = 3f;
    [SerializeField] [Min(0f)] private float cooldownPerLevel = 0.4f;
    [SerializeField] [Min(0.01f)] private float minCooldown = 1.2f;
    [SerializeField] [Min(0)] private int baseDamage = 8;
    [SerializeField] [Min(0)] private int damagePerLevel = 4;

    private readonly List<Enemy> targets = new();

    private float timer;
    private float arcLeft;

    private void Update()
    {
        FadeArcs();
        if (Level == 0) return;

        timer -= Time.deltaTime;
        if (timer > 0f) return;

        enemies.CollectNearest(transform.position, range, Mathf.Min(Level + 1, arcs.Length), targets);
        if (targets.Count > 0) Discharge();
    }

    private void Discharge()
    {
        timer = Mathf.Max(minCooldown, baseCooldown - cooldownPerLevel * Level);
        arcLeft = arcTime;

        for (int i = 0; i < targets.Count; i++)
        {
            Draw(arcs[i], transform.position, targets[i].transform.position);
            targets[i].TakeDamage(baseDamage + damagePerLevel * Level);
        }

        EventBus<Zapped>.Raise(new Zapped());
    }

    private void Draw(LineRenderer arc, Vector3 from, Vector3 to)
    {
        Vector3 side = Vector3.Cross((to - from).normalized, Vector3.forward);
        arc.positionCount = points;

        for (int i = 0; i < points; i++)
        {
            Vector3 point = Vector3.Lerp(from, to, i / (points - 1f));
            if (i > 0 && i < points - 1) point += side * Random.Range(-jitter, jitter);
            arc.SetPosition(i, point);
        }

        arc.enabled = true;
    }

    private void FadeArcs()
    {
        if (arcLeft <= 0f) return;

        arcLeft -= Time.deltaTime;
        if (arcLeft > 0f) return;

        foreach (LineRenderer arc in arcs) arc.enabled = false;
    }
}
