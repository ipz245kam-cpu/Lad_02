using System;
using System.IO;

class Logger
{
    public void Log(string message)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"[LOG] {message}");
        Console.ResetColor();
    }

    public void Error(string message)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"[ERROR] {message}");
        Console.ResetColor();
    }

    public void Warn(string message)
    {
        Console.ForegroundColor = ConsoleColor.DarkYellow;
        Console.WriteLine($"[WARN] {message}");
        Console.ResetColor();
    }
}

class FileWriter
{
    private string _filePath;

    public FileWriter(string filePath)
    {
        _filePath = filePath;
    }

    public void Write(string message)
    {
        File.AppendAllText(_filePath, message);
    }

    public void WriteLine(string message)
    {
        File.AppendAllText(_filePath, message + Environment.NewLine);
    }
}

class FileLogger : Logger
{
    private FileWriter _fileWriter;

    public FileLogger(string filePath)
    {
        _fileWriter = new FileWriter(filePath);
    }

    public new void Log(string message)
    {
        base.Log(message);
        _fileWriter.WriteLine($"[LOG] {message}");
    }

    public new void Error(string message)
    {
        base.Error(message);
        _fileWriter.WriteLine($"[ERROR] {message}");
    }

    public new void Warn(string message)
    {
        base.Warn(message);
        _fileWriter.WriteLine($"[WARN] {message}");
    }
}

class Task1_Adapter
{
    public static void Run()
    {
        Console.WriteLine("===== Завдання 1: Адаптер =====\n");

        FileLogger logger = new FileLogger("log.txt");

        logger.Log("Програма запущена");
        logger.Warn("Увага! Низький заряд батареї");
        logger.Error("Помилка підключення до бази даних");

        Console.WriteLine("\nЛоги також записані у файл log.txt");
    }
}