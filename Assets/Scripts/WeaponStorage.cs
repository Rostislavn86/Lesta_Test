// 08.10.2025 AI-Tag
// This was created with the help of Assistant, a Unity Artificial Intelligence product.
public class WeaponStorage
{
    // Поля для хранения экземпляров оружия
    private Weapon sword = new Weapon("Меч", 25, "Рубящий");
    private Weapon axe = new Weapon("Топор", 30, "Рубящий");
    private Weapon bow = new Weapon("Лук", 15, "Колющий");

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
    public Weapon GetAxe()
    {
        return axe;
    }

    /// <summary>
    /// Получить экземпляр оружия "Лук".
    /// </summary>
    public Weapon GetBow()
    {
        return bow;
    }
}