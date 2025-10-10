//Проверочный класс 

using UnityEngine;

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

        // Устанавливаем класс персонажу
        //myCharacter.SetClass(rogue);

        // Создаем хранилище оружия
        WeaponStorage weaponStorage = new WeaponStorage();
        //myCharacter.EquipWeapon(weaponStorage.GetAxe());

        // Устанавливаем класс через класс хранилище персонажей
        CharacterClassStorage classStorage = new CharacterClassStorage();
        myCharacter.SetClass(classStorage.GetRogue());

        // Экипируем оружие
        Weapon sword = new Weapon("Меч", 25, "рубящий");
        //myCharacter.EquipWeapon(sword);



        // Прокачиваем параметры
        myCharacter.LevelUp("strength", 5);
        myCharacter.LevelUp("agility", 3);



        // Выводим информацию в консоль
        Debug.Log($"Персонаж {myCharacter.name} имеет класс {myCharacter.className}, силу {myCharacter.strength}, ловкость {myCharacter.agility}, выносливость {myCharacter.endurance}.");
        Debug.Log("Оружие персонажа" + myCharacter.equippedWeapon.name);

        // 09.10.2025 AI-Tag
        // This was created with the help of Assistant, a Unity Artificial Intelligence product.

        // 08.10.2025 AI-Tag
        // This was created with the help of Assistant, a Unity Artificial Intelligence product.

        // Создаем хранилище врагов
        EnemyStorage enemyStorage = new EnemyStorage();

        // Получаем экземпляры врагов
        Enemy goblin = enemyStorage.GetGoblin();
        Enemy skeleton = enemyStorage.GetSkeleton();

        // Выводим информацию о врагах
        Debug.Log($"Враг: {goblin.Name}, Здоровье: {goblin.Health}, Урон Оружия: {goblin.WeaponDamage}, Награда: {goblin.Reward}");
        Debug.Log($"Враг: {skeleton.Name}, Здоровье: {skeleton.Health}, Урон Оружия: {skeleton.WeaponDamage}, Особенности: {skeleton.SpecialFeatures}, Награда: {skeleton.Reward}");

        //---------------------------------
        // Создаем хранилище классов
        //CharacterClassStorage classStorage = new CharacterClassStorage();

        // Создаем персонажа
        Character hero = new Character("Герой");

        // Добавляем классы персонажу
        hero.AddClass(classStorage.GetWarrior());
        hero.AddClass(classStorage.GetRogue());



        // Пробуем добавить уже существующий класс
        hero.AddClass(classStorage.GetWarrior());

    }
}