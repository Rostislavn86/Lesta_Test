using UnityEngine;

/// <summary>
/// Класс, описывающий тип персонажа (например, Разбойник, Воин, Варвар).
/// </summary>
public class CharacterClass
{
    public string className { get; private set; }
    public string description { get; private set; }

    public CharacterClass(string className, string description)
    {
        this.className = className;
        this.description = description;
    }
}