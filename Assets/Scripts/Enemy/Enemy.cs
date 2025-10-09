
/// <summary>
/// Класс, описывающий врага.
/// </summary>
public class Enemy
{
    public string Name { get; private set; }
    public int Health { get; private set; }
    public int WeaponDamage { get; private set; }
    public int Strength { get; private set; }
    public int Agility { get; private set; }
    public int Endurance { get; private set; }
    public string SpecialFeatures { get; private set; }
    public string Reward { get; private set; }

    public Enemy(string name, int health, int weaponDamage, int strength, int agility, int endurance, string specialFeatures, string reward)
    {
        Name = name;
        Health = health;
        WeaponDamage = weaponDamage;
        Strength = strength;
        Agility = agility;
        Endurance = endurance;
        SpecialFeatures = specialFeatures;
        Reward = reward;
    }


}