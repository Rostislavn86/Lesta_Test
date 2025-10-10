using System.Collections.Generic;

using System.Threading;

/// <summary>
/// Класс для хранения экземпляров классов персонажей.
/// </summary>
public class CharacterClassStorage
{
    // Поля для хранения экземпляров классов персонажей
    private CharacterClass rogue = new CharacterClass("Разбойник", "Мастер скрытности и ловкости.");
    private CharacterClass warrior = new CharacterClass("Воин", "Сильный и выносливый боец.");
    private CharacterClass barbarian = new CharacterClass("Варвар", "Дикий и мощный воин.");

    //Добавим метод для получения всех доступных классов, чтобы можно было легко работать с ними при создании мультиклассов.
    /// <summary>
    /// Получить список всех доступных классов.
    /// </summary>
    public List<CharacterClass> GetAllClasses()
    {
        return new List<CharacterClass> { warrior, rogue, barbarian };
    }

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