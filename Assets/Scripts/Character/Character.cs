using UnityEngine;
using UnityEngine.TextCore.Text;

/// <summary>
/// Основной класс персонажа, содержащий базовые параметры.
/// </summary>
public class Character
{
    public string name { get; set; }
    public int strength { get; set; }
    public int agility { get; set; }
    public int endurance { get; set; }
    public string className { get; private set; } 
    public Weapon equippedWeapon { get; private set; }

    public int level;

    public Character(string name)
    {
        this.name = name;
        this.strength = 10;
        this.agility = 10;
        this.endurance = 10;
        this.className = string.Empty; // Изначально класс не задан
        this.level = 1;//При создании уровень равен 1
    }

    /// <summary>
    /// Установить класс персонажа.
    /// </summary>
    public void SetClass(CharacterClass characterClass)
    {
        //выбираем стартоый класс персонажа
        this.className = characterClass.className;
        //и тут же его экепируем начальным оружием
        EquipStartWeapon();
        Debug.Log($"{this.name} теперь имеет класс {this.className}");
    }

    /// <summary>
    /// Экипировать оружие.
    /// </summary>
    public void EquipWeapon(Weapon weapon)
    {
        equippedWeapon = weapon;
       Debug.Log($"{this.name} экипировал {weapon.name}");
    }

    //Экипировать начальное оружие
    public void EquipStartWeapon()
    {
        WeaponStorage weaponStorage = new WeaponStorage();

        if (this.className == "Разбойник") 
        {
            this.equippedWeapon = weaponStorage.GetClub();
        }
    }

    /// <summary>
    /// Прокачать параметр персонажа.
    /// </summary>
    public void LevelUp(string attribute, int amount)
    {
        switch (attribute.ToLower())
        {
            case "strength":
                this.strength += amount;
                break;
            case "agility":
                this.agility += amount;
                break;
            case "endurance":
                this.endurance += amount;
                break;
            default:
                Debug.LogWarning("Неизвестный параметр для прокачки.");
                break;
        }
        Debug.Log($"{this.name} прокачал {attribute} на {amount}.");
    }
}