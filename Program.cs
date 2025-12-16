using System;
using System.Collections.Generic;
using System.Linq;

namespace OOP_Lab7
{
    class Program
    {
        private static Random rnd = new Random();
        // Перемістимо characters та maxCount на рівень класу для зручності
        private static List<GameCharacter> characters = new List<GameCharacter>();
        private static int maxCount = 0; // Буде встановлено у Main

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("Введіть максимальну кількість персонажів:");
            while (!int.TryParse(Console.ReadLine(), out maxCount) || maxCount <= 0)
            {
                Console.WriteLine("❌ Помилка! Введіть число > 0:");
            }

            // Обнулення лічильників для чистого старту програми
            GameCharacter.ResetStaticCountersForTesting();

            int choice;

            do
            {
                Console.Clear();
                ShowMenu();
                Console.Write("Ваш вибір: ");

                if (!int.TryParse(Console.ReadLine(), out choice) || choice < 0 || choice > 9) 
                {
                    Console.WriteLine("❌ Невірний вибір. Будь ласка, введіть число від 0 до 9.");
                    continue;
                }

                switch (choice)
                {
                    case 1: AddCharacter(characters, maxCount); break;
                    case 2: ShowAll(characters); break;
                    case 3: SearchCharacter(characters); break;
                    case 4: DemoBehavior(characters); break;
                    case 5: DeleteCharacter(characters); break;
                    case 6: DemoStaticMethods(); break;
                    case 7: SaveCollectionMenu(); break;
                    case 8: ReadCollectionMenu(); break;
                    case 9: ClearCollection(); break;
                    case 0: Console.WriteLine("Вихід із програми..."); break;

                }

                if (choice != 0)
                {
                    Console.WriteLine("\nНатисніть будь-яку клавішу для продовження...");
                    Console.ReadKey(true);
                }

            } while (choice != 0);
        }

        // НОВІ МЕТОДИ ДЛЯ LAB-7 (I/O)

        // ПУНКТ 9: Очистити колекцію
        private static void ClearCollection()
        {
            Console.WriteLine("\n--- ОЧИЩЕННЯ КОЛЕКЦІЇ ---");
            if (characters.Count == 0)
            {
                Console.WriteLine("Список вже порожній!");
                return;
            }

            // Коректно зменшуємо ActiveCount для всіх об'єктів
            int countBefore = characters.Count;
            for (int i = 0; i < countBefore; i++)
            {
                GameCharacter.DecreaseActiveCount();
            }

            characters.Clear();
            Console.WriteLine($"✅ Колекцію успішно очищено. Видалено {countBefore} об'єктів.");
        }

        // ПУНКТ 7: Зберегти колекцію об'єктів
        private static void SaveCollectionMenu()
        {
            Console.WriteLine("\n--- ЗБЕРЕГТИ КОЛЕКЦІЮ ---");
            if (characters.Count == 0)
            {
                Console.WriteLine("Колекція порожня. Зберігаємо лише заголовок.");
            }

            Console.WriteLine("1 – зберегти у файл *.csv");
            Console.WriteLine("2 – зберегти у файл *.json");
            Console.Write("Ваш вибір: ");

            if (int.TryParse(Console.ReadLine(), out int choice) && (choice == 1 || choice == 2))
            {
                string extension = (choice == 1) ? ".csv" : ".json";
                Console.Write($"Введіть ім'я файлу ({extension}): ");
                string filePath = Console.ReadLine() + extension;
                bool success = false;

                if (choice == 1)
                {
                    success = FileManager.SaveToCsv(characters, filePath);
                }
                else
                {
                    success = FileManager.SaveToJson(characters, filePath);
                }

                if (success) Console.WriteLine($"✅ Колекцію успішно збережено у {filePath}.");

            }
            else
            {
                Console.WriteLine("Невірний вибір.");
            }
        }

        // ПУНКТ 8: Зчитати колекцію об'єктів
        private static void ReadCollectionMenu()
        {
            Console.WriteLine("\n--- ЗЧИТАТИ КОЛЕКЦІЮ ---");
            Console.WriteLine("1 – зчитати з файлу *.csv");
            Console.WriteLine("2 – зчитати з файлу *.json");
            Console.Write("Ваш вибір: ");

            if (int.TryParse(Console.ReadLine(), out int choice) && (choice == 1 || choice == 2))
            {
                string extension = (choice == 1) ? ".csv" : ".json";
                Console.Write($"Введіть ім'я файлу ({extension}) для читання: ");
                string filePath = Console.ReadLine() + extension;

                List<GameCharacter> newCharacters = new List<GameCharacter>();
                int deserializedCount = 0;

                if (choice == 1)
                {
                    newCharacters = FileManager.ReadFromCsv(filePath, out deserializedCount);
                }
                else
                {
                    newCharacters = FileManager.ReadFromJson(filePath, out deserializedCount);
                }

                // Логіка додавання зчитаних об'єктів до основної колекції (вимога Lab-7)
                if (newCharacters.Count > 0)
                {
                    characters.AddRange(newCharacters);
                    Console.WriteLine($"\n✅ Успішно зчитано {deserializedCount} коректних об'єктів.");
                    Console.WriteLine($"(До поточної колекції додано {newCharacters.Count} об'єктів)");
                }
                else
                {
                    Console.WriteLine("❌ Не вдалося зчитати жодного коректного об'єкта або файл порожній.");
                }
            }
            else
            {
                Console.WriteLine("Невірний вибір.");
            }
        }

        private static void ShowMenu()
        {
            Console.WriteLine("===== М Е Н Ю =====");
            Console.WriteLine("1 - Додати персонажа");
            Console.WriteLine("2 - Переглянути всіх персонажів");
            Console.WriteLine("3 - Знайти персонажа");
            Console.WriteLine("4 - Демонстрація поведінки");
            Console.WriteLine("5 - Видалити персонажа");
            Console.WriteLine("6 - Продемонструвати static-методи");
            Console.WriteLine("7 – Зберегти колекцію об'єктів у файлі");
            Console.WriteLine("8 – Зчитати колекцію об'єктів з файлу");
            Console.WriteLine("9 – Очистити колекцію об'єктів");
            Console.WriteLine("0 - Вийти");
            Console.WriteLine("-------------------");
        }

        // 1. ДОДАВАННЯ (Змін немає)
        static void AddCharacter(List<GameCharacter> list, int max)
        {
            if (list.Count >= max)
            {
                Console.WriteLine("Досягнуто максимальної кількості персонажів!");
                return;
            }

            Console.WriteLine("1 - Ввести параметри вручну");
            Console.WriteLine("2 - Ввести рядок (TryParse)");
            Console.Write("Ваш вибір: ");

            int mode;
            while (!int.TryParse(Console.ReadLine(), out mode) || (mode != 1 && mode != 2))
                Console.WriteLine("❌ Введіть 1 або 2");

            // Додавання через TryParse
            if (mode == 2)
            {
                Console.WriteLine("Формат рядка: Name;Class;Level;Health;XP");
                Console.Write("Введіть рядок: ");
                string input = Console.ReadLine();

                if (CharacterManager.AddCharacterFromString(list, input))
                {
                    Console.WriteLine("✅ Персонажа успішно додано через TryParse!");
                }
                else
                {
                    Console.WriteLine("❌ Некоректний формат рядка або недійсна валідація!");
                }
                return;
            }

            // Додавання вручну
            Console.Write("Ім’я персонажа: ");
            string name = Console.ReadLine();

            int level;
            Console.Write("Рівень (1–100): ");
            while (!int.TryParse(Console.ReadLine(), out level) || level < 1 || level > 100)
            {
                Console.WriteLine("❌ Введіть число від 1 до 100!");
                Console.Write("Рівень (1–100): ");
            }

            int health;
            Console.Write("Здоровʼя (0–100): ");
            while (!int.TryParse(Console.ReadLine(), out health) || health < 0 || health > 100)
            {
                Console.WriteLine("❌ Введіть число від 0 до 100!");
                Console.Write("Здоровʼя (0–100): ");
            }

            double xp;
            Console.Write("Досвід: ");
            while (!double.TryParse(Console.ReadLine(), out xp) || xp < 0)
            {
                Console.WriteLine("❌ Введіть додатне число!");
                Console.Write("Досвід: ");
            }

            int cls;
            Console.WriteLine("Клас (0-Warrior, 1-Mage, 2-Archer, 3-Healer, 4-Assassin): ");
            while (!int.TryParse(Console.ReadLine(), out cls) || cls < 0 || cls > 4)
                Console.WriteLine("❌ Введіть число від 0 до 4!");

            CharacterClass classType = (CharacterClass)cls;
            int ctor = rnd.Next(1, 4);
            GameCharacter ch;

            try
            {
                switch (ctor)
                {
                    case 1:
                        ch = new GameCharacter(true);
                        Console.WriteLine("🟢 Використано конструктор БЕЗ параметрів");
                        ch.Name = name;
                        ch.Level = level;
                        ch.Health = health;
                        ch.Experience = xp;
                        ch.SetClass(classType);
                        break;

                    case 2:
                        ch = new GameCharacter(name, classType);
                        Console.WriteLine("🟡 Використано конструктор (name, class)");
                        ch.Level = level;
                        ch.Health = health;
                        ch.Experience = xp;
                        break;

                    default:
                        ch = new GameCharacter(name, level, health, xp, classType);
                        Console.WriteLine("🔵 Використано ПОВНИЙ конструктор");
                        break;
                }

                list.Add(ch);
                Console.WriteLine("Персонажа успішно додано!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}");
            }
        }

        // 2. ВИВІД (Змін немає)
        static void ShowAll(List<GameCharacter> list)
        {
            Console.WriteLine($"Загальна кількість створених персонажів: {GameCharacter.CreatedCount}");
            Console.WriteLine($"Активних персонажів: {GameCharacter.ActiveCount}");

            if (list.Count == 0)
            {
                Console.WriteLine("Список порожній!");
                return;
            }

            Console.WriteLine("\nН-р| Імʼя       | Клас       | Рівень | HP  | XP");
            Console.WriteLine("-------------------------------------------------");

            for (int i = 0; i < list.Count; i++)
            {
                var c = list[i];
                Console.WriteLine($"{i + 1,2} | {c.Name,-10} | {c.ClassType,-10} | {c.Level,6} | {c.Health,3} | {c.Experience}");
            }
        }

        // 3. ПОШУК (Змін немає)
        static void SearchCharacter(List<GameCharacter> list)
        {
            if (list.Count == 0)
            {
                Console.WriteLine("Список порожній!");
                return;
            }

            int option;
            Console.WriteLine("Шукати за:\n1 - Імʼям\n2 - Класом");
            while (!int.TryParse(Console.ReadLine(), out option) || (option != 1 && option != 2))
                Console.WriteLine("❌ Введіть 1 або 2!");

            List<GameCharacter> found;

            if (option == 1)
            {
                Console.Write("Введіть імʼя: ");
                string name = Console.ReadLine();
                // ВИКЛИК CharacterManager
                found = CharacterManager.SearchByName(list, name);
            }
            else
            {
                int cls;
                Console.Write("Введіть клас (0–4): ");
                while (!int.TryParse(Console.ReadLine(), out cls) || cls < 0 || cls > 4)
                    Console.WriteLine("❌ Введіть число від 0 до 4!");

                // ВИКЛИК CharacterManager
                found = CharacterManager.SearchByClass(list, (CharacterClass)cls);
            }

            if (found.Count == 0)
            {
                Console.WriteLine("❌ Персонажів не знайдено.");
                return;
            }

            foreach (var c in found)
                c.ShowStats();

        }

        // 4. ПОВЕДІНКА (Змін немає)
        static void DemoBehavior(List<GameCharacter> list)
        {
            if (list.Count == 0)
            {
                Console.WriteLine("Список порожній!");
                return;
            }

            Console.Write("Введіть імʼя персонажа: ");
            string name = Console.ReadLine();

            var ch = list.Find(c => c.Name == name);
            if (ch == null)
            {
                Console.WriteLine("❌ Персонажа не знайдено!");
                return;
            }

            int act;
            Console.WriteLine("1 - Завдати шкоди\n2 - Зцілити\n3 - Додати XP");
            while (!int.TryParse(Console.ReadLine(), out act) || act < 1 || act > 3)
                Console.WriteLine("❌ Введіть число від 1 до 3!");

            if (act == 1)
            {
                int dmg;
                Console.Write("Шкода: ");
                while (!int.TryParse(Console.ReadLine(), out dmg) || dmg < 0)
                    Console.WriteLine("❌ Введіть додатне число!");

                int type;
                while (true)
                {
                    Console.WriteLine("1 - Звичайна атака\n2 - Атака зі зброєю");
                    if (int.TryParse(Console.ReadLine(), out type) && (type == 1 || type == 2))
                        break;
                    Console.WriteLine("❌ Введіть 1 або 2!");
                }

                if (type == 1)
                {
                    Console.WriteLine($"⚔ Звичайна атака! Шкода: {dmg}");
                    ch.TakeDamage(dmg);
                }
                else
                {
                    ch.TakeDamage(dmg, "меч");
                }
            }
            else if (act == 2)
            {
                int heal;
                Console.Write("Зцілити на: ");
                while (!int.TryParse(Console.ReadLine(), out heal) || heal < 0)
                    Console.WriteLine("❌ Введіть додатне число!");
                Console.WriteLine($"{name} зцілюється на {heal} HP!");
                ch.Heal(heal);
            }
            else
            {
                double xp;
                Console.Write("XP: ");
                while (!double.TryParse(Console.ReadLine(), out xp) || xp < 0)
                    Console.WriteLine("❌ Введіть додатне число!");
                Console.WriteLine($"{name} отримує {xp} XP!");
                ch.GainExperience(xp);
            }
        }

        // 5. ВИДАЛЕННЯ (Змін немає)
        static void DeleteCharacter(List<GameCharacter> list)
        {
            if (list.Count == 0)
            {
                Console.WriteLine("Список порожній!");
                return;
            }

            int mode;
            while (true)
            {
                Console.WriteLine("Видалити за:");
                Console.WriteLine("1 - Номером");
                Console.WriteLine("2 - Класом");
                Console.Write("Ваш вибір: ");

                if (int.TryParse(Console.ReadLine(), out mode) && (mode == 1 || mode == 2))
                    break;

                Console.WriteLine("Помилка! Введіть 1 або 2.");
            }

            // 🔹 Видалення за номером
            if (mode == 1)
            {
                int index;
                while (true)
                {
                    Console.Write("Номер персонажа: ");
                    if (int.TryParse(Console.ReadLine(), out index) &&
                        index >= 1 && index <= list.Count)
                        break;

                    Console.WriteLine("Невірний номер!");
                }

                // ВИКЛИК CharacterManager
                if (CharacterManager.RemoveCharacterByIndex(list, index - 1))
                {
                    Console.WriteLine("Персонажа видалено.");
                }
                else
                {
                    Console.WriteLine("❌ Помилка видалення.");
                }
            }
            // 🔹 Видалення за класом
            else
            {
                int cls;
                while (true)
                {
                    Console.Write("Клас (0–4): ");
                    if (int.TryParse(Console.ReadLine(), out cls) && cls >= 0 && cls <= 4)
                        break;

                    Console.WriteLine("Помилка! Введіть число від 0 до 4.");
                }

                // ВИКЛИК CharacterManager
                int removedCount = CharacterManager.RemoveCharactersByClass(list, (CharacterClass)cls);

                if (removedCount == 0)
                    Console.WriteLine("Персонажів цього класу не знайдено.");
                else
                {
                    Console.WriteLine($"Видалено персонажів: {removedCount}");
                }

            }
        }

        // 6. Static-методи (Змін немає)
        static void DemoStaticMethods()
        {
            Console.WriteLine("\n=== Static-методи класу GameCharacter ===");
            Console.WriteLine($"Кількість створених персонажів: {GameCharacter.CreatedCount}");
            Console.WriteLine($"Активних персонажів: {GameCharacter.ActiveCount}");

            Console.WriteLine(GameCharacter.GetGameInfo());

            string example = "Arthur;0;10;80;150";
            Console.WriteLine("\nTryParse приклад:");
            Console.WriteLine(example);

            if (GameCharacter.TryParse(example, out GameCharacter ch))
            {
                Console.WriteLine("Успішно:");
                Console.WriteLine(ch);

                // Оскільки це TryParse, який успішно створив об'єкт,
                // ми повинні його видалити, щоб не впливати на ActiveCount 
                // під час подальшої роботи програми.
                GameCharacter.DecreaseActiveCount();
            }
            else
            {
                Console.WriteLine("❌ Помилка парсингу");
            }
        }
    }
}