// 08.10.2025 AI-Tag
// This was created with the help of Assistant, a Unity Artificial Intelligence product.

// 08.10.2025 AI-Tag
// This was created with the help of Assistant, a Unity Artificial Intelligence product.

/// <summary>
/// Класс для хранения экземпляров классов персонажей.
/// </summary>
public class CharacterClassStorage
{
    // Поля для хранения экземпляров классов персонажей
    private CharacterClass rogue = new CharacterClass("Разбойник", "Мастер скрытности и ловкости.");
    private CharacterClass warrior = new CharacterClass("Воин", "Сильный и выносливый боец.");
    private CharacterClass barbarian = new CharacterClass("Варвар", "Дикий и мощный воин.");

    /// <summary>
    /// Получить экземпляр класса "Разбойник".
    /// </summary>
    public CharacterClass GetRogue()
    {
        return rogue;
    }

    /// <summary>
    /// Получить экземпляр класса "Воин".
    /// </summary>
    public CharacterClass GetWarrior()
    {
        return warrior;
    }

    /// <summary>
    /// Получить экземпляр класса "Варвар".
    /// </summary>
    public CharacterClass GetBarbarian()
    {
        return barbarian;
    }
}