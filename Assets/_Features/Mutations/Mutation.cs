using UnityEngine;

public abstract class Mutation : MonoBehaviour
{
    [Header("References")]
    [SerializeField] protected EnemySpawner enemies;

    public int Level { get; private set; }

    public void LevelUp()
    {
        Level++;
        OnLevelUp();
    }

    protected virtual void OnLevelUp() { }
}
