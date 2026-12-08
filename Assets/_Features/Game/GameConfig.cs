using UnityEngine;

[CreateAssetMenu(fileName = "GameConfig", menuName = "Survivors/Game Config")]
public class GameConfig : ScriptableObject
{
    [Header("Run")]
    public float runDuration = 180f;
    public Vector2 arenaHalfSize = new(14f, 9f);

    [Header("Player")]
    public int playerHealth = 100;
    public float playerSpeed = 5f;
    public float invulnerabilityTime = 0.5f;
    public float pickupRadius = 2f;

    [Header("Weapon")]
    public int bulletDamage = 10;
    public float fireInterval = 0.6f;
    public float bulletSpeed = 11f;
    public float bulletLifetime = 2f;
    public int spreadCount = 3;
    public float spreadAngle = 15f;
    public int ringCount = 10;

    [Header("Upgrades")]
    public int upgradeDamage = 4;
    public float upgradeIntervalMultiplier = 0.85f;
    public float upgradeSpeed = 0.6f;
    public int upgradeHeal = 30;

    [Header("Spawn")]
    public float spawnInterval = 1.2f;
    public float minSpawnInterval = 0.25f;
    public float spawnDistance = 11f;
    public int maxEnemies = 150;
    public int chaserWeight = 6;
    public int shooterWeight = 2;
    public int dasherWeight = 2;
    public float shooterUnlockTime = 30f;
    public float dasherUnlockTime = 75f;

    [Header("Boss")]
    public float bossTime = 120f;
    public int bossChildren = 8;
    public int bossBullets = 14;

    [Header("Experience")]
    public int firstLevelExperience = 5;
    public int experiencePerLevel = 4;
}
