// 08.10.2025 AI-Tag
// This was created with the help of Assistant, a Unity Artificial Intelligence product.
public class WeaponStorage
{
    // Поля для хранения экземпляров оружия
    private Weapon sword = new Weapon("Меч", 3, "Рубящий");
    private Weapon club = new Weapon("Дубина", 3, "Дробящий");
    private Weapon dagger = new Weapon("Кинжал", 2, "Колющий");
    private Weapon axe = new Weapon("Топор", 4, "Рубящий");
    private Weapon spear = new Weapon("Копьё", 3, "Колющий");
    private Weapon legendarySword = new Weapon("Легендарный меч", 10, "Рубящий");

    /// <summary>
    /// Получить экземпляр оружия "Меч".
    /// </summary>
    public Weapon GetSword()
    {
        return sword;
    }

    /// <summary>
    /// Получить экземпляр оружия "Топор".
    /// </summary>
    public Weapon GetClub()
    {
        return club;
    }

    /// <summary>
    /// Получить экземпляр оружия "Лук".
    /// </summary>
    public Weapon GetDagger()
    {
        return dagger;
    }

    public Weapon GetAxe()
    {
        return axe;
    }

    public Weapon GetSpear()
    {
        return spear;
    }

    public Weapon GetLegendarySword()
    {
        return legendarySword;
    }
}