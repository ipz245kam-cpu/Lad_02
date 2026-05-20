using System;
using System.IO;

// ===== ЗАВДАННЯ 4: СТРАТЕГІЯ =====

// Інтерфейс стратегії завантаження
interface IImageLoader
{
    byte[] Load(string source);
}

// Завантаження з файлової системи
class FileSystemLoader : IImageLoader
{
    public byte[] Load(string source)
    {
        Console.WriteLine($"[FileSystemLoader]: Завантаження з файлу: {source}");
        // Симулюємо завантаження з файлу
        return new byte[] { 1, 2, 3, 4, 5 };
    }
}

// Завантаження з мережі
class NetworkLoader : IImageLoader
{
    public byte[] Load(string source)
    {
        Console.WriteLine($"[NetworkLoader]: Завантаження з мережі: {source}");
        // Симулюємо завантаження з мережі
        return new byte[] { 10, 20, 30, 40, 50 };
    }
}

// Image елемент з стратегією
class LightImageNode
{
    private string _href;
    private IImageLoader _loader;
    private byte[] _imageData;

    public LightImageNode(string href)
    {
        _href = href;
        _loader = DetectLoader(href);
    }

    private IImageLoader DetectLoader(string href)
    {
        if (href.StartsWith("http://") || href.StartsWith("https://"))
            return new NetworkLoader();
        else
            return new FileSystemLoader();
    }

    public void Load()
    {
        _imageData = _loader.Load(_href);
        Console.WriteLine($"[Image]: Завантажено {_imageData.Length} байт");
    }

    public string OuterHTML => $"<img src=\"{_href}\"/>";
}

class Task4_Strategy
{
    public static void Run()
    {
        Console.WriteLine("\n===== Завдання 4: Стратегія =====\n");

        // Завантаження з файлової системи
        var localImage = new LightImageNode("C:\\images\\photo.jpg");
        localImage.Load();
        Console.WriteLine(localImage.OuterHTML);

        Console.WriteLine();

        // Завантаження з мережі
        var networkImage = new LightImageNode("https://example.com/image.png");
        networkImage.Load();
        Console.WriteLine(networkImage.OuterHTML);
    }
}