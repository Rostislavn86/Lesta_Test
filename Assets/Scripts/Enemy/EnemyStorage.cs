/// <summary>
/// Класс для хранения экземпляров врагов.
/// </summary>
public class EnemyStorage
{
    private Enemy goblin;
    private Enemy skeleton;

    public EnemyStorage()
    {
        // Создаем экземпляры врагов
        goblin = new Enemy(
            "Гоблин",
            health: 5,
            weaponDamage: 2,
            strength: 1,
            agility: 1,
            endurance: 1,
            specialFeatures: "нет",
            reward: "Кинжал"
        );

        skeleton = new Enemy(
            "Скелет",
            health: 10,
            weaponDamage: 2,
            strength: 2,
            agility: 2,
            endurance: 1,
            specialFeatures: "получает вдвое больше урона, если бьют дробящим оружием",
            reward: "Дубина"
        );
    }

    /// <summary>
    /// Получить экземпляр врага "Гоблин".
    /// </summary>
    public Enemy GetGoblin()
    {
        return goblin;
    }

    /// <summary>
    /// Получить экземпляр врага "Скелет".
    /// </summary>
    public Enemy GetSkeleton()
    {
        return skeleton;
    }
}