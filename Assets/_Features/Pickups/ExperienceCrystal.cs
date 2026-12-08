using System;
using UnityEngine;

public class ExperienceCrystal : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] [Min(0f)] private float flySpeed = 10f;
    [SerializeField] [Min(0f)] private float collectDistance = 0.3f;

    private Transform target;
    private Action<ExperienceCrystal> onCollected;

    private float radius;
    private bool attracted;
    private bool collected;

    public int Amount { get; private set; }

    private void Update()
    {
        if (collected) return;

        float distance = Vector2.Distance(transform.position, target.position);
        if (distance <= radius) attracted = true;
        if (!attracted) return;

        if (distance < collectDistance) {collected = true; onCollected(this); return;}

        transform.position = Vector3.MoveTowards(transform.position, target.position, flySpeed * Time.deltaTime);
    }

    public void Spawn(Transform follow, float pickupRadius, int amount, Action<ExperienceCrystal> callback)
    {
        target = follow;
        radius = pickupRadius;
        Amount = amount;
        onCollected = callback;
        attracted = false;
        collected = false;
    }
}
