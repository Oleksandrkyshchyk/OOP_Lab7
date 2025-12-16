using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;

namespace OOP_Lab7
{
    public static class FileManager
    {
        // 1. CSV СЕРІАЛІЗАЦІЯ (SaveToCsv)

        public static bool SaveToCsv(List<GameCharacter> list, string path)
        {
            try
            {
                if (list == null || list.Count == 0)
                {
                    File.WriteAllText(path, "Name;ClassType;Level;Health;Experience"); // Якщо порожньо, пишемо лише заголовок
                    return true;
                }

                List<string> lines = new List<string>();

                // Додаємо заголовок
                lines.Add("Name;ClassType;Level;Health;Experience");

                // Поелементна серіалізація
                foreach (var item in list)
                {
                    lines.Add(item.ToString());
                }

                File.WriteAllLines(path, lines);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Помилка збереження CSV: {ex.Message}");
                return false;
            }
        }

        // 2. CSV ДЕСЕРІАЛІЗАЦІЯ (ReadFromCsv)

        public static List<GameCharacter> ReadFromCsv(string path, out int deserializedCount)
        {
            List<GameCharacter> characters = new List<GameCharacter>();
            deserializedCount = 0;

            try
            {
                if (!File.Exists(path))
                {
                    Console.WriteLine("❌ Файл не знайдено.");
                    return characters;
                }

                List<string> lines = new List<string>();

                // КОРЕКЦІЯ: Читання за допомогою StreamReader, який правильно обробляє BOM
                // і використовує UTF8, щоб уникнути проблем із ручним редагуванням файлу.
                using (StreamReader reader = new StreamReader(path, System.Text.Encoding.UTF8))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        lines.Add(line);
                    }
                }

                // Якщо файл порожній (містить тільки заголовок), lines.Count буде 1
                if (lines.Count <= 1)
                {
                    return characters;
                }

                // Пропускаємо заголовок (перший елемент)
                IEnumerable<string> dataLines = lines.Skip(1);

                foreach (string line in dataLines)
                {
                    // Важливо: перевіряємо, чи рядок не порожній після Trim (якщо є порожні рядки в кінці)
                    string trimmedLine = line.Trim();
                    if (string.IsNullOrWhiteSpace(trimmedLine)) continue;

                    // Десеріалізація з використанням TryParse
                    if (GameCharacter.TryParse(trimmedLine, out GameCharacter character))
                    {
                        characters.Add(character);
                        deserializedCount++;
                    }
                    // Ігноруємо "биті" рядки.
                }

                return characters;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Помилка читання CSV: {ex.Message}");
                return characters;
            }
        }

        // 3. ЗБЕРЕЖЕННЯ В JSON(SaveToJson)

        public static bool SaveToJson(List<GameCharacter> list, string path)
        {
            try
            {
                // Одночасна JSON-серіалізація всієї колекції
                string jsonString = JsonConvert.SerializeObject(list, Formatting.Indented);

                File.WriteAllText(path, jsonString);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Помилка збереження JSON: {ex.Message}");
                return false;
            }
        }

        // 4. JSON ДЕСЕРІАЛІЗАЦІЯ (ReadFromJson)

        public static List<GameCharacter> ReadFromJson(string path, out int deserializedCount)
        {
            deserializedCount = 0;

            try
            {
                if (!File.Exists(path))
                {
                    Console.WriteLine("❌ Файл не знайдено.");
                    return new List<GameCharacter>();
                }

                string jsonString = File.ReadAllText(path);

                // Одночасна JSON-десеріалізація всієї колекції
                List<GameCharacter> characters = JsonConvert.DeserializeObject<List<GameCharacter>>(jsonString);

                if (characters != null)
                {

                    foreach (var character in characters)
                    {
                        deserializedCount++;
                        GameCharacter.IncreaseActiveCount();
                    }

                    return characters;
                }

                return new List<GameCharacter>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Помилка читання JSON: {ex.Message}");
                return new List<GameCharacter>();
            }
        }
    }
}