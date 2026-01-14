using System;

class Program
{
    static void Main()
    {
        string rawData = " иванов иван,петров петр, сидорова Анна, бобров БОРИС ";

        Console.WriteLine("--- Форматирование списка пользователей ---");
        Console.WriteLine($"Исходная строка: \"{rawData}\"");
        Console.WriteLine();

        // Разделяем строку на пары "фамилия имя"
        string[] pairs = rawData.Split(',');

        Console.WriteLine("Отформатированный список:");

        int index = 1;

        foreach (string pair in pairs)
        {
            // Убираем лишние пробелы
            string cleaned = pair.Trim();

            // Разделяем фамилию и имя
            string[] parts = cleaned.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length == 2)
            {
                string lastName = Capitalize(parts[0]);
                string firstName = Capitalize(parts[1]);

                Console.WriteLine($"{index}. {lastName} {firstName}");
                index++;
            }
        }
    }

    // Метод для приведения слова к нужному регистру
    static string Capitalize(string word)
    {
        word = word.ToLower();
        return char.ToUpper(word[0]) + word.Substring(1);
    }
}