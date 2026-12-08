using UnityEngine;

public class ShooterEnemy : Enemy
{
    private const float RetreatRange = 0.6f;
    private const float FireRange = 1.2f;

    private float cooldown;

    protected override void ResetState() => cooldown = 0f;

    protected override void Move(Vector2 toPlayer)
    {
        float distance = toPlayer.magnitude;

        if (distance > Config.attackRange) Step(toPlayer, Config.speed);
        else if (distance < Config.attackRange * RetreatRange) Step(-toPlayer, Config.speed);
    }

    protected override void Attack(Vector2 toPlayer)
    {
        cooldown -= Time.deltaTime;
        if (cooldown > 0f || toPlayer.magnitude > Config.attackRange * FireRange) return;

        Bullets.Spawn(transform.position, toPlayer, Config.bulletSpeed, Config.attackDamage, false);
        cooldown = Config.attackInterval;
    }
}
