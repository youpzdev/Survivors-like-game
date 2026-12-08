using UnityEngine;

public class ChaserEnemy : Enemy
{
    protected override void Move(Vector2 toPlayer) => Step(toPlayer, Config.speed);
}
