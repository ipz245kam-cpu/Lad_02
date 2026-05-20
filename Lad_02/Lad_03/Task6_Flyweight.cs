using System;
using System.Collections.Generic;
using System.IO;
using System.Diagnostics;

// ===== ЗАВДАННЯ 6: ЛЕГКОВАГОВИК =====

// Легковаговик — спільні незмінні дані елемента
class ElementFlyweight
{
    public string TagName { get; }
    public DisplayType DisplayType { get; }
    public ClosingType ClosingType { get; }
    public List<string> CssClasses { get; }

    public ElementFlyweight(string tagName, DisplayType displayType,
        ClosingType closingType, List<string> cssClasses)
    {
        TagName = tagName;
        DisplayType = displayType;
        ClosingType = closingType;
        CssClasses = cssClasses;
    }
}

// Фабрика легковаговиків
class FlyweightFactory
{
    private Dictionary<string, ElementFlyweight> _cache = new();

    public ElementFlyweight GetFlyweight(string tagName)
    {
        if (!_cache.ContainsKey(tagName))
        {
            _cache[tagName] = new ElementFlyweight(
                tagName,
                tagName == "p" || tagName == "h1" ||
                tagName == "h2" || tagName == "blockquote"
                    ? DisplayType.Block : DisplayType.Inline,
                ClosingType.WithClosing,
                new List<string>()
            );
        }
        return _cache[tagName];
    }

    public int CacheSize => _cache.Count;
}

// Легкий елемент що використовує flyweight
class LightElementNodeFlyweight
{
    private ElementFlyweight _flyweight;
    public string Text { get; }

    public LightElementNodeFlyweight(ElementFlyweight flyweight, string text)
    {
        _flyweight = flyweight;
        Text = text;
    }

    public string OuterHTML =>
        $"<{_flyweight.TagName}>{Text}</{_flyweight.TagName}>";
}

class Task6_Flyweight
{
    public static void Run()
    {
        Console.WriteLine("\n===== Завдання 6: Легковаговик =====\n");
        string[] lines = File.ReadAllLines(@"C:\Users\kosar\Desktop\КПЗ\Lad_02\Lad_02\bin\Debug\net10.0\book.txt");
        var factory = new FlyweightFactory();

        // БЕЗ легковаговика
        var nodesWithout = new List<LightElementNode>();
        bool isFirst = true;
        foreach (var line in lines)
        {
            if (string.IsNullOrWhiteSpace(line)) continue;

            string tag;
            if (isFirst) { tag = "h1"; isFirst = false; }
            else if (line.Length < 20) tag = "h2";
            else if (line[0] == ' ') tag = "blockquote";
            else tag = "p";

            var node = new LightElementNode(tag, DisplayType.Block,
                ClosingType.WithClosing, new List<string>());
            node.AddChild(new LightTextNode(line.Trim()));
            nodesWithout.Add(node);
        }

        long memWithout = GC.GetTotalMemory(true);
        Console.WriteLine($"Кількість елементів: {nodesWithout.Count}");
        Console.WriteLine($"Пам'ять БЕЗ легковаговика: {memWithout} байт");

        // З легковаговиком
        var nodesWith = new List<LightElementNodeFlyweight>();
        isFirst = true;
        foreach (var line in lines)
        {
            if (string.IsNullOrWhiteSpace(line)) continue;

            string tag;
            if (isFirst) { tag = "h1"; isFirst = false; }
            else if (line.Length < 20) tag = "h2";
            else if (line[0] == ' ') tag = "blockquote";
            else tag = "p";

            var flyweight = factory.GetFlyweight(tag);
            nodesWith.Add(new LightElementNodeFlyweight(flyweight, line.Trim()));
        }

        long memWith = GC.GetTotalMemory(true);
        Console.WriteLine($"Пам'ять З легковаговиком: {memWith} байт");
        Console.WriteLine($"Унікальних flyweight об'єктів: {factory.CacheSize}");

        // Показуємо перші 5 елементів
        Console.WriteLine("\n=== Перші 5 елементів ===");
        for (int i = 0; i < Math.Min(5, nodesWith.Count); i++)
            Console.WriteLine(nodesWith[i].OuterHTML);
    }
}