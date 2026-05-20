using System;
using System.IO;
using System.Text.RegularExpressions;

// ===== ЗАВДАННЯ 4: ПРОКСІ =====

// Інтерфейс
interface ITextReader
{
    char[][] Read(string filePath);
}

// 1. Основний клас
class SmartTextReader : ITextReader
{
    public char[][] Read(string filePath)
    {
        string[] lines = File.ReadAllLines(filePath);
        char[][] result = new char[lines.Length][];
        for (int i = 0; i < lines.Length; i++)
            result[i] = lines[i].ToCharArray();
        return result;
    }
}

// 2. Проксі з логуванням
class SmartTextChecker : ITextReader
{
    private SmartTextReader _reader = new SmartTextReader();

    public char[][] Read(string filePath)
    {
        Console.WriteLine($"[LOG] Відкриття файлу: {filePath}");
        char[][] result = _reader.Read(filePath);
        Console.WriteLine($"[LOG] Файл успішно прочитано");
        Console.WriteLine($"[LOG] Кількість рядків: {result.Length}");
        int totalChars = 0;
        foreach (var line in result)
            totalChars += line.Length;
        Console.WriteLine($"[LOG] Загальна кількість символів: {totalChars}");
        Console.WriteLine($"[LOG] Файл закрито");
        return result;
    }
}

// 3. Проксі з обмеженням доступу
class SmartTextReaderLocker : ITextReader
{
    private SmartTextReader _reader = new SmartTextReader();
    private Regex _lockedPattern;

    public SmartTextReaderLocker(string pattern)
    {
        _lockedPattern = new Regex(pattern);
    }

    public char[][] Read(string filePath)
    {
        if (_lockedPattern.IsMatch(filePath))
        {
            Console.WriteLine("Access denied!");
            return null;
        }
        return _reader.Read(filePath);
    }
}

class Task4_Proxy
{
    public static void Run()
    {
        Console.WriteLine("\n===== Завдання 4: Проксі =====\n");

        // Створюємо тестовий файл
        string testFile = "test.txt";
        File.WriteAllLines(testFile, new string[]
        {
            "Перший рядок тексту",
            "Другий рядок тексту",
            "Третій рядок тексту"
        });

        // SmartTextChecker — логування
        Console.WriteLine("-- SmartTextChecker --");
        ITextReader checker = new SmartTextChecker();
        checker.Read(testFile);

        Console.WriteLine();

        // SmartTextReaderLocker — блокування secret файлів
        Console.WriteLine("-- SmartTextReaderLocker --");
        ITextReader locker = new SmartTextReaderLocker("secret");

        Console.Write("Читаємо test.txt: ");
        var result = locker.Read(testFile);
        if (result != null) Console.WriteLine("Успішно прочитано!");

        Console.Write("Читаємо secret.txt: ");
        locker.Read("secret.txt");
    }
}