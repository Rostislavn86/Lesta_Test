using System.Collections.Generic;
using System.Xml.Linq;
using UnityEngine;
using UnityEngine.TextCore.Text;

/// <summary>
/// ќсновной класс персонажа, содержащий базовые параметры.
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


    // Ќовый список дл€ хранени€ нескольких классов
    public List<CharacterClass> Classes { get; private set; }

    public Character(string name)
    {
        this.name = name;
        this.strength = 10;
        this.agility = 10;
        this.endurance = 10;
        this.className = string.Empty; // »значально класс не задан
        this.level = 1;//ѕри создании уровень равен 1

        Classes = new List<CharacterClass>(); // »нициализаци€ списка классов

    }


    /// <summary>
    /// ƒобавить новый класс персонажу.
    /// </summary>
    public void AddClass(CharacterClass characterClass)
    {
        if (!Classes.Contains(characterClass))
        {
            Classes.Add(characterClass);
            Debug.Log($"{name} получил класс {characterClass.className}.");
        }
        else
        {
            Debug.Log($"{name} уже имеет класс {characterClass.className}.");
        }
    }



    /// <summary>
    /// ”становить класс персонажа.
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
    /// Ёкипировать оружие.
    /// </summary>
    public void EquipWeapon(Weapon weapon)
    {
        equippedWeapon = weapon;
       Debug.Log($"{this.name} экипировал {weapon.name}");
    }

    //Ёкипировать начальное оружие
    public void EquipStartWeapon()
    {
        WeaponStorage weaponStorage = new WeaponStorage();

        if (this.className == "–азбойник") 
        {
            this.equippedWeapon = weaponStorage.GetClub();
        }
    }

    /// <summary>
    /// ѕрокачать параметр персонажа.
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
                Debug.LogWarning("Ќеизвестный параметр дл€ прокачки.");
                break;
        }
        Debug.Log($"{this.name} прокачал {attribute} на {amount}.");
    }
}