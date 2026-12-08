using UnityEngine;

[CreateAssetMenu(fileName = "EnemyConfig", menuName = "Survivors/Enemy Config")]
public class EnemyConfig : ScriptableObject
{
    public int health = 20;
    public float speed = 2f;
    public int contactDamage = 8;
    public float contactRange = 0.7f;
    public int experience = 1;
    public Color color = Color.white;
    public float radius = 0.4f;

    [Header("Attack")]
    public float attackInterval = 2f;
    public float attackRange = 6f;
    public int attackDamage = 8;
    public float bulletSpeed = 6f;
    public float dashSpeed = 10f;
    public float dashDuration = 0.35f;
    public float dashWindup = 0.6f;
}
