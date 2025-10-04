// 04.10.2025 AI-Tag
// This was created with the help of Assistant, a Unity Artificial Intelligence product.

using UnityEngine;

/// <summary>
/// Класс, описывающий тип персонажа (например, Разбойник, Воин, Варвар).
/// </summary>
public class CharacterClass
{
    public string ClassName { get; private set; }
    public string Description { get; private set; }

    public CharacterClass(string className, string description)
    {
        ClassName = className;
        Description = description;
    }
}