using UnityEngine;

public class DasherEnemy : Enemy
{
    private enum State { Walk, Windup, Dash }

    private State state;
    private Vector2 dashDirection;

    private float timer;
    private float cooldown;

    protected override void ResetState()
    {
        state = State.Walk;
        dashDirection = Vector2.zero;
        timer = 0f;
        cooldown = 0f;
    }

    protected override void Move(Vector2 toPlayer)
    {
        if (state == State.Walk) Step(toPlayer, Config.speed);
        else if (state == State.Dash) Step(dashDirection, Config.dashSpeed);
    }

    protected override void Attack(Vector2 toPlayer)
    {
        cooldown -= Time.deltaTime;
        timer -= Time.deltaTime;

        if (state == State.Walk) TryWindup(toPlayer);
        else if (state == State.Windup) Windup();
        else if (timer <= 0f) {state = State.Walk; cooldown = Config.attackInterval;}
    }

    private void TryWindup(Vector2 toPlayer)
    {
        if (toPlayer.magnitude > Config.attackRange || cooldown > 0f) return;

        state = State.Windup;
        timer = Config.dashWindup;
        dashDirection = toPlayer.normalized;
    }

    private void Windup()
    {
        if (Mathf.Repeat(timer, 0.2f) > 0.1f) Flash();
        if (timer > 0f) return;

        state = State.Dash;
        timer = Config.dashDuration;
    }
}
