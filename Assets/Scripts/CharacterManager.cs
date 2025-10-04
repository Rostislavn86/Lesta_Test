// 04.10.2025 AI-Tag
// This was created with the help of Assistant, a Unity Artificial Intelligence product.

using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.TextCore.Text;

public class CharacterManager : MonoBehaviour
{
    void Start()
    {
        // Создаем персонажа
        Character myCharacter = new Character("Герой");

        // Создаем классы
        CharacterClass rogue = new CharacterClass("Разбойник", "Мастер скрытности и ловкости.");
        CharacterClass warrior = new CharacterClass("Воин", "Сильный и выносливый боец.");
        CharacterClass barbarian = new CharacterClass("Варвар", "Дикий и мощный воин.");

        // Добавляем классы персонажу
        myCharacter.AddClass(rogue);
        myCharacter.AddClass(warrior);

        // Создаем оружие
        Weapon sword = new Weapon("Меч", 25);

        // Экипируем оружие
        myCharacter.EquipWeapon(sword);
        
        // Прокачиваем параметры
        myCharacter.LevelUp("strength", 5);
        myCharacter.LevelUp("agility", 3);

        //получаем последний вызываемый класс  
        CharacterClass lastAddedClass = myCharacter.GetLastAddedClass();
        GetLastAddedClass(lastAddedClass);

        Debug.Log($"Персонаж {myCharacter.Name} имеет силу {myCharacter.Strength}, ловкость {myCharacter.Agility}, выносливость {myCharacter.Endurance}.");
    }

    // Выводим информацию о последнем добавленном классе
    public void GetLastAddedClass(CharacterClass lastAddedClass)
    {

        if (lastAddedClass != null)
        {
            Debug.Log($"Последний добавленный класс: {lastAddedClass.ClassName} - {lastAddedClass.Description}");
        }
        else
        {
            Debug.Log("У персонажа пока нет классов.");
        }

    }

}