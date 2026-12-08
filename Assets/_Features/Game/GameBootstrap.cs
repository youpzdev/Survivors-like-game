using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameBootstrap : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameConfig config;
    [SerializeField] private PlayerHealth player;
    [SerializeField] private PlayerMovement movement;
    [SerializeField] private PlayerWeapon weapon;
    [SerializeField] private PlayerBody body;
    [SerializeField] private EnemySpawner enemies;
    [SerializeField] private CrystalSpawner crystals;

    [Space(5)]
    [Header("Mutations")]
    [SerializeField] private OrbitMutation orbit;
    [SerializeField] private PoisonTrail poison;
    [SerializeField] private ElectricMutation electric;
    [SerializeField] private SpikeMutation spikes;

    [Space(5)]
    [Header("Views")]
    [SerializeField] private HudView hudView;
    [SerializeField] private LevelUpView levelUpView;
    [SerializeField] private EndView endView;

    private RunModel run;
    private ExperienceModel experience;

    private RunController runController;
    private HudController hud;
    private LevelUpController levelUp;
    private EndController end;

    private bool finished;

    private void Awake()
    {
        Time.timeScale = 1f;
    }

    private void Start()
    {
        run = new RunModel(config.runDuration);
        experience = new ExperienceModel(config.firstLevelExperience, config.experiencePerLevel);
        BossModel boss = new();
        crystals.Init(experience);

        IFireStrategy nearest = new NearestTargetStrategy(enemies);
        weapon.SetStrategy(nearest);

        runController = new RunController(run, boss);
        hud = new HudController(player.Model, experience, run, boss, hudView);
        levelUp = new LevelUpController(experience, levelUpView, CreateUpgrades(nearest));
        end = new EndController(endView, Restart);

        player.Model.Died += Lose;
        experience.LeveledUp += OnLeveledUp;
    }

    private void Update()
    {
        if (finished) return;

        runController.Tick(Time.deltaTime);
        if (run.IsOver) Finish(true);
    }

    private void OnDestroy()
    {
        player.Model.Died -= Lose;
        experience.LeveledUp -= OnLeveledUp;

        runController.Dispose();
        hud.Dispose();
        levelUp.Dispose();
        end.Dispose();
    }

    private Upgrade[] CreateUpgrades(IFireStrategy nearest)
    {
        IFireStrategy spread = new SpreadStrategy(config.spreadCount, config.spreadAngle);
        IFireStrategy ring = new RingStrategy(config.ringCount);

        return new[]
        {
            Weapon(UpgradeKind.Aim, "Третий глаз", "Стрельба по ближайшему врагу", nearest),
            Weapon(UpgradeKind.Spread, "Тройной хоботок", "Несколько снарядов по направлению движения", spread),
            Weapon(UpgradeKind.Ring, "Поры", "Снаряды во все стороны", ring),
            Create(UpgradeKind.Damage, "Токсины", "+" + config.upgradeDamage + " к урону снаряда", () => weapon.AddDamage(config.upgradeDamage)),
            Create(UpgradeKind.Rate, "Железы", "Пауза между выстрелами короче на " + Mathf.RoundToInt((1f - config.upgradeIntervalMultiplier) * 100f) + "%", () => weapon.SpeedUp(config.upgradeIntervalMultiplier)),
            Create(UpgradeKind.Speed, "Жгутик", "Плыть быстрее", () => movement.AddSpeed(config.upgradeSpeed)),
            Create(UpgradeKind.Heal, "Регенерация", "Восстановить " + config.upgradeHeal + " здоровья", () => player.Model.Heal(config.upgradeHeal)),
            Create(UpgradeKind.Orbit, "Симбионты", "Спутники кружат и кусают врагов", orbit.LevelUp),
            Create(UpgradeKind.Poison, "Ядовитый след", "Лужи яда там, где ты проплыл", poison.LevelUp),
            Create(UpgradeKind.Electric, "Разряд", "Бьёт током ближайших врагов", electric.LevelUp),
            Create(UpgradeKind.Spikes, "Шипы", "Ранят всех, кто подплыл вплотную", spikes.LevelUp)
        };
    }

    private Upgrade Weapon(UpgradeKind kind, string title, string description, IFireStrategy strategy) => Create(kind, title, description, () => weapon.SetStrategy(strategy), () => !weapon.Uses(strategy));
    private Upgrade Create(UpgradeKind kind, string title, string description, Action effect, Func<bool> available = null) => new(kind, title, description, () => {effect(); body.Evolve(kind);}, available);

    private void Lose() => Finish(false);

    private void OnLeveledUp()
    {
        body.Grow(experience.Level);
        EventBus<LevelGained>.Raise(new LevelGained());
    }

    private void Finish(bool won)
    {
        if (finished) return;

        finished = true;
        levelUp.Close();
        levelUp.Dispose();
        EventBus<RunEnded>.Raise(new RunEnded { won = won });
        end.Finish(won, experience.Level, run.Elapsed, run.Eaten);
    }

    private void Restart()
    {
        Pooling.ClearAll(true);
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
