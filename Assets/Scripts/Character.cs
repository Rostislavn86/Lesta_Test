// 04.10.2025 AI-Tag
// This was created with the help of Assistant, a Unity Artificial Intelligence product.

using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// Основной класс персонажа, содержащий базовые параметры.
/// </summary>
public class Character
{
    public string Name { get; set; }
    public int Strength { get; set; }
    public int Agility { get; set; }
    public int Endurance { get; set; }
    public List<CharacterClass> Classes { get; private set; }
    public Weapon EquippedWeapon { get; private set; }

    public Character(string name)
    {
        Name = name;
        Strength = 10;
        Agility = 10;
        Endurance = 10;
        Classes = new List<CharacterClass>();
    }

    /// <summary>
    /// Добавить новый класс персонажу (мультикласс).
    /// </summary>
    public void AddClass(CharacterClass characterClass)
    {
        if (!Classes.Contains(characterClass))
        {
            Classes.Add(characterClass);
            Debug.Log($"{Name} теперь имеет класс {characterClass.ClassName}");
        }
    }

    /// <summary>
    /// Получить последний добавленный класс персонажа.
    /// </summary>
    public CharacterClass GetLastAddedClass()
    {
        if (Classes.Count > 0)
        {
            return Classes[Classes.Count - 1];
        }
        return null; // Если классов нет, возвращаем null
    }

    /// <summary>
    /// Экипировать оружие.
    /// </summary>
    public void EquipWeapon(Weapon weapon)
    {
        EquippedWeapon = weapon;
        Debug.Log($"{Name} экипировал {weapon.Name}");
    }

    /// <summary>
    /// Прокачать параметр персонажа.
    /// </summary>
    public void LevelUp(string attribute, int amount)
    {
        switch (attribute.ToLower())
        {
            case "strength":
                Strength += amount;
                break;
            case "agility":
                Agility += amount;
                break;
            case "endurance":
                Endurance += amount;
                break;
            default:
                Debug.LogWarning("Неизвестный параметр для прокачки.");
                break;
        }
        Debug.Log($"{Name} прокачал {attribute} на {amount}.");
    }
}