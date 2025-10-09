using UnityEngine;

/// <summary>
/// Класс, описывающий оружие.
/// </summary>
public class Weapon
{
    public string name { get; private set; }
    public int damage { get; private set; }

    public string typeOfDamage;

    public Weapon(string name, int damage,string typeOfDamage)
    {
        this.name = name;
        this.damage = damage;
        this.typeOfDamage = typeOfDamage;
    }
}