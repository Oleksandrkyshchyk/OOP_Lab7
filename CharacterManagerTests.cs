using Microsoft.VisualStudio.TestTools.UnitTesting;
using OOP_Lab7;
using System.Collections.Generic;
using System.Linq;

namespace OOP_Lab7_Test
{
    [TestClass]
    [DoNotParallelize]
    public class CharacterManagerTests
    {
        // SETUP / CLEANUP

        [TestInitialize]
        public void Setup()
        {
            GameCharacter.ResetStaticCountersForTesting();
        }

        // ДОПОМІЖНІ МЕТОДИ (SetupManagerList, CleanupManagerList)

        private List<GameCharacter> SetupManagerList()
        {
            // Створюємо список, щоб ActiveCount коректно збільшувався
            List<GameCharacter> list = new List<GameCharacter>
            {
                new GameCharacter("Warrior1", CharacterClass.Warrior),
                new GameCharacter("Mage1", CharacterClass.Mage),
                new GameCharacter("Warrior2", CharacterClass.Warrior)
            };
            return list;
        }

        private void CleanupManagerList(List<GameCharacter> list)
        {
            // Зменшуємо ActiveCount для всіх об'єктів, створених у SetupTestList
            int count = list.Count;
            list.Clear();
            for (int i = 0; i < count; i++)
            {
                GameCharacter.DecreaseActiveCount();
            }
        }

        // Нові тести для CharacterManager (Логіка колекцій)

        [TestMethod]
        public void AddCharacterFromString_ValidData_ShouldReturnTrueAndIncreaseCount()
        {
            // Arrange
            List<GameCharacter> list = new List<GameCharacter>();
            string validData = "TestHero;1;50;100;10.5";
            int initialActiveCount = GameCharacter.ActiveCount;

            // Act
            bool result = CharacterManager.AddCharacterFromString(list, validData);

            // Assert
            Assert.IsTrue(result);
            Assert.AreEqual(1, list.Count);
            Assert.AreEqual(initialActiveCount + 1, GameCharacter.ActiveCount);

            // Cleanup
            CharacterManager.RemoveCharacterByIndex(list, 0);
        }

        [TestMethod]
        public void AddCharacterFromString_InvalidData_ShouldReturnFalse_BadName()
        {
            // Arrange
            List<GameCharacter> list = new List<GameCharacter>();
            int initialActiveCount = GameCharacter.ActiveCount;
            string invalidData = "ad;0;1;100;0"; // Некоректне ім'я

            // Act
            bool result = CharacterManager.AddCharacterFromString(list, invalidData);

            // Assert
            Assert.IsFalse(result);
            Assert.AreEqual(0, list.Count);
            Assert.AreEqual(initialActiveCount, GameCharacter.ActiveCount);
        }

        [TestMethod]
        public void AddCharacterFromString_InvalidData_ShouldReturnFalse_InvalidClass()
        {
            // Arrange
            List<GameCharacter> list = new List<GameCharacter>();
            int initialActiveCount = GameCharacter.ActiveCount;
            string invalidData = "Hero;99;1;100;0"; // Некоректний клас (за межами enum)

            // Act
            bool result = CharacterManager.AddCharacterFromString(list, invalidData);

            // Assert
            Assert.IsFalse(result);
            Assert.AreEqual(0, list.Count);
            Assert.AreEqual(initialActiveCount, GameCharacter.ActiveCount);
        }

        [TestMethod]
        public void AddCharacterFromString_InvalidData_ShouldReturnFalse_WrongPartCount()
        {
            // Arrange
            List<GameCharacter> list = new List<GameCharacter>();
            int initialActiveCount = GameCharacter.ActiveCount;
            string invalidData = "Hero;0;1;100"; // Некоректна кількість параметрів

            // Act
            bool result = CharacterManager.AddCharacterFromString(list, invalidData);

            // Assert
            Assert.IsFalse(result);
            Assert.AreEqual(0, list.Count);
            Assert.AreEqual(initialActiveCount, GameCharacter.ActiveCount);
        }

        // ТЕСТУВАННЯ ПОШУКУ

        [TestMethod]
        public void SearchByName_ShouldReturnMatchingCharacters()
        {
            // Arrange
            List<GameCharacter> list = SetupManagerList();

            // Act
            List<GameCharacter> found = CharacterManager.SearchByName(list, "Warrior1");

            // Assert
            Assert.AreEqual(1, found.Count);
            Assert.AreEqual("Warrior1", found[0].Name);

            // Cleanup
            CleanupManagerList(list);
        }

        [TestMethod]
        public void SearchByName_ShouldReturnEmptyListIfNotFound()
        {
            // Arrange
            List<GameCharacter> list = SetupManagerList();

            // Act
            List<GameCharacter> found = CharacterManager.SearchByName(list, "Healer");

            // Assert
            Assert.AreEqual(0, found.Count);

            // Cleanup
            CleanupManagerList(list);
        }

        [TestMethod]
        public void SearchByClass_ShouldReturnMultipleMatches()
        {
            // Arrange
            List<GameCharacter> list = SetupManagerList();

            // Act
            List<GameCharacter> found = CharacterManager.SearchByClass(list, CharacterClass.Warrior);

            // Assert
            Assert.AreEqual(2, found.Count);
            Assert.IsTrue(found.All(c => c.ClassType == CharacterClass.Warrior));

            // Cleanup
            CleanupManagerList(list);
        }

        [TestMethod]
        public void SearchByClass_ShouldReturnEmptyListIfNoMatches()
        {
            // Arrange
            List<GameCharacter> list = SetupManagerList();

            // Act
            List<GameCharacter> found = CharacterManager.SearchByClass(list, CharacterClass.Assassin);

            // Assert
            Assert.AreEqual(0, found.Count);

            // Cleanup
            CleanupManagerList(list);
        }

        // ТЕСТУВАННЯ ВИДАЛЕННЯ

        [TestMethod]
        public void RemoveCharactersByClass_ShouldRemoveAllMatchesAndDecreaseActiveCount()
        {
            // Arrange
            List<GameCharacter> list = SetupManagerList();
            int initialActiveCount = GameCharacter.ActiveCount;

            // Act
            int removed = CharacterManager.RemoveCharactersByClass(list, CharacterClass.Warrior);

            // Assert
            Assert.AreEqual(2, removed);
            Assert.AreEqual(1, list.Count);
            Assert.AreEqual(initialActiveCount - 2, GameCharacter.ActiveCount);
            Assert.AreEqual(CharacterClass.Mage, list[0].ClassType);

            // Cleanup (видаляємо останній об'єкт)
            CharacterManager.RemoveCharacterByIndex(list, 0);
        }

        [TestMethod]
        public void RemoveCharactersByClass_ShouldReturnZeroIfNoMatches()
        {
            // Arrange
            List<GameCharacter> list = SetupManagerList();
            int initialActiveCount = GameCharacter.ActiveCount;

            // Act
            int removed = CharacterManager.RemoveCharactersByClass(list, CharacterClass.Assassin);

            // Assert
            Assert.AreEqual(0, removed);
            Assert.AreEqual(3, list.Count);
            Assert.AreEqual(initialActiveCount, GameCharacter.ActiveCount);

            // Cleanup
            CleanupManagerList(list);
        }


        [TestMethod]
        public void RemoveCharacterByIndex_ShouldRemoveOneItemAndDecreaseActiveCount()
        {
            // Arrange
            List<GameCharacter> list = SetupManagerList();
            int initialActiveCount = GameCharacter.ActiveCount;

            // Act
            bool success = CharacterManager.RemoveCharacterByIndex(list, 1);

            // Assert
            Assert.IsTrue(success);
            Assert.AreEqual(2, list.Count);
            Assert.AreEqual(initialActiveCount - 1, GameCharacter.ActiveCount);
            Assert.AreEqual("Warrior2", list[1].Name);

            // Cleanup (видаляємо решту)
            CleanupManagerList(list);
        }

        [TestMethod]
        public void RemoveCharacterByIndex_InvalidIndex_ShouldReturnFalseAndNotChangeCount()
        {
            // Arrange
            List<GameCharacter> list = SetupManagerList();
            int initialActiveCount = GameCharacter.ActiveCount;

            // Act
            bool success = CharacterManager.RemoveCharacterByIndex(list, 99);

            // Assert
            Assert.IsFalse(success);
            Assert.AreEqual(3, list.Count);
            Assert.AreEqual(initialActiveCount, GameCharacter.ActiveCount);

            // Cleanup
            CleanupManagerList(list);
        }

        // ----------------------------------------------------
        // ТЕСТУВАННЯ ФАЙЛОВОГО МЕНЕДЖМЕНТУ (LAB-7)
        // ----------------------------------------------------

        [TestMethod]
        public void SaveToCsv_ShouldCreateFileWithHeaderAndData()
        {
            // Arrange
            List<GameCharacter> list = SetupManagerList();
            string path = "test_output.csv";

            // Act
            bool success = FileManager.SaveToCsv(list, path);
            string[] lines = File.ReadAllLines(path);

            // Assert
            Assert.IsTrue(success);
            Assert.AreEqual(list.Count + 1, lines.Length); // +1 для заголовка
            Assert.IsTrue(lines[0].Contains("Name;ClassType;Level")); // Перевірка заголовка

            // Cleanup
            CleanupManagerList(list);
            File.Delete(path);
        }

        [TestMethod]
        public void ReadFromCsv_ShouldSkipHeaderAndBrokenLines()
        {
            // Arrange
            string path = "test_broken_input.csv";
            int initialActiveCount = GameCharacter.ActiveCount;

            // Створюємо тестовий файл:
            // 1. Заголовок
            // 2. Коректний рядок (Warrior)
            // 3. Битий рядок (недостатньо параметрів)
            // 4. Коректний рядок (Mage)
            // 5. Битий рядок (некоректний рівень: 500)
            string[] content = new[] {
                "Name;ClassType;Level;Health;Experience",
                "Valid1;0;10;100;50",
                "Broken1;0;10",
                "Valid2;1;1;90;5",
                "Broken2;0;500;100;10"};
            File.WriteAllLines(path, content);

            // Act
            List<GameCharacter> readList = FileManager.ReadFromCsv(path, out int deserializedCount);

            // Assert
            Assert.AreEqual(2, readList.Count); // Очікуємо лише 2 коректних об'єкта
            Assert.AreEqual(2, deserializedCount); // Лічильник коректно порахував 2

            // Важливо: перевіряємо, що ActiveCount збільшився лише на 2
            Assert.AreEqual(initialActiveCount + 2, GameCharacter.ActiveCount);
            Assert.AreEqual("Valid1", readList[0].Name);

            // Cleanup
            // Оскільки TryParse в ReadFromCsv вже створив об'єкти та збільшив ActiveCount,
            // тепер ми повинні їх видалити.
            CleanupManagerList(readList);
            File.Delete(path);
        }

        [TestMethod]
        public void SaveToJson_ShouldCreateFileWithRenamedProperties()
        {
            // Arrange
            List<GameCharacter> list = SetupManagerList();
            string path = "test_output.json";

            // Act
            bool success = FileManager.SaveToJson(list, path);
            string jsonContent = File.ReadAllText(path);

            // Assert
            Assert.IsTrue(success, "Помилка: SaveToJson повернув false.");
            // Перевірка, що використовуються перейменовані властивості
            Assert.IsTrue(jsonContent.Contains("\"CharName\""), "Не знайдено перейменованої властивості CharName.");
            Assert.IsTrue(jsonContent.Contains("\"Lvl\""), "Не знайдено перейменованої властивості Lvl.");
            Assert.IsTrue(jsonContent.Contains("\"HP\""), "Не знайдено перейменованої властивості HP.");

            // Перевірка, що НЕ використовується оригінальне ім'я "Name"
            Assert.IsFalse(jsonContent.Contains("\"Name\""), "Помилка: Оригінальне ім'я \"Name\" не було виключено.");

            // Cleanup
            CleanupManagerList(list);
            File.Delete(path);
        }

        [TestMethod]
        public void ReadFromJson_ShouldRestoreCollectionAndIncreaseActiveCount()
        {
            // Arrange
            string path = "test_read.json";
            int initialActiveCount = GameCharacter.ActiveCount;
            // Створюємо коректний JSON (використовуючи перейменовані атрибути)
            string jsonContent = @"
[
      { ""CharName"": ""JSONHero"", ""ClassType"": 0, ""Lvl"": 50, ""HP"": 100, ""Experience"": 100.5, ""IsAlive"": true },
      { ""CharName"": ""JSONMage"", ""ClassType"": 1, ""Lvl"": 1, ""HP"": 10, ""Experience"": 5.0, ""IsAlive"": true }
    ]";
            File.WriteAllText(path, jsonContent);

            // Act
            List<GameCharacter> readList = FileManager.ReadFromJson(path, out int deserializedCount);

            // Assert
            Assert.AreEqual(2, readList.Count);
            Assert.AreEqual(2, deserializedCount);
            Assert.AreEqual("JSONHero", readList[0].Name);

            // Важливо: перевіряємо, що ActiveCount збільшився коректно завдяки IncreaseActiveCount()
            Assert.AreEqual(initialActiveCount + 2, GameCharacter.ActiveCount);

            // Cleanup
            CleanupManagerList(readList);
            File.Delete(path);
        }

        [TestMethod]
        public void ClearCollection_ShouldResetListAndActiveCount()
        {
            // Arrange
            List<GameCharacter> list = SetupManagerList(); // 3 об'єкти
            int initialCreatedCount = GameCharacter.CreatedCount;

            // Act
            int countBefore = list.Count;

            // Ручна реалізація логіки очищення з Program.cs:
            for (int i = 0; i < countBefore; i++)
            {
                GameCharacter.DecreaseActiveCount();
            }
            list.Clear();

            // Assert
            Assert.AreEqual(0, list.Count);
            Assert.AreEqual(0, GameCharacter.ActiveCount);
            // CreatedCount має залишитися незмінним
            Assert.AreEqual(initialCreatedCount, GameCharacter.CreatedCount);
        }
    }
}