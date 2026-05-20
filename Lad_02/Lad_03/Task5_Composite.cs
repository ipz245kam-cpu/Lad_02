using System;
using System.Collections.Generic;

// ===== ЗАВДАННЯ 5: КОМПОНУВАЛЬНИК =====

// Базовий клас
abstract class LightNode
{
    public abstract string OuterHTML { get; }
    public abstract string InnerHTML { get; }
}

// Текстовий вузол
class LightTextNode : LightNode
{
    private string _text;

    public LightTextNode(string text)
    {
        _text = text;
    }

    public override string OuterHTML => _text;
    public override string InnerHTML => _text;
}

// Тип відображення
enum DisplayType { Block, Inline }

// Тип закриття
enum ClosingType { Single, WithClosing }

// Елемент вузол
class LightElementNode : LightNode
{
    private string _tagName;
    private DisplayType _displayType;
    private ClosingType _closingType;
    private List<string> _cssClasses;
    private List<LightNode> _children;

    public LightElementNode(string tagName, DisplayType displayType,
        ClosingType closingType, List<string> cssClasses = null)
    {
        _tagName = tagName;
        _displayType = displayType;
        _closingType = closingType;
        _cssClasses = cssClasses ?? new List<string>();
        _children = new List<LightNode>();
    }

    public int ChildCount => _children.Count;

    public void AddChild(LightNode node)
    {
        _children.Add(node);
    }

    private string ClassAttribute =>
        _cssClasses.Count > 0 ? $" class=\"{string.Join(" ", _cssClasses)}\"" : "";

    public override string InnerHTML
    {
        get
        {
            string result = "";
            foreach (var child in _children)
                result += child.OuterHTML;
            return result;
        }
    }

    public override string OuterHTML
    {
        get
        {
            if (_closingType == ClosingType.Single)
                return $"<{_tagName}{ClassAttribute}/>";

            return $"<{_tagName}{ClassAttribute}>{InnerHTML}</{_tagName}>";
        }
    }
}

class Task5_Composite
{
    public static void Run()
    {
        Console.WriteLine("\n===== Завдання 5: Компонувальник =====\n");

        // Створюємо таблицю
        var table = new LightElementNode("table", DisplayType.Block,
            ClosingType.WithClosing, new List<string> { "table" });

        // Рядок заголовку
        var thead = new LightElementNode("thead", DisplayType.Block, ClosingType.WithClosing);
        var headerRow = new LightElementNode("tr", DisplayType.Block, ClosingType.WithClosing);

        var th1 = new LightElementNode("th", DisplayType.Inline, ClosingType.WithClosing);
        th1.AddChild(new LightTextNode("Ім'я"));
        var th2 = new LightElementNode("th", DisplayType.Inline, ClosingType.WithClosing);
        th2.AddChild(new LightTextNode("Вік"));
        var th3 = new LightElementNode("th", DisplayType.Inline, ClosingType.WithClosing);
        th3.AddChild(new LightTextNode("Місто"));

        headerRow.AddChild(th1);
        headerRow.AddChild(th2);
        headerRow.AddChild(th3);
        thead.AddChild(headerRow);
        table.AddChild(thead);

        // Тіло таблиці
        var tbody = new LightElementNode("tbody", DisplayType.Block, ClosingType.WithClosing);

        string[][] rows = {
            new[] { "Олена", "22", "Київ" },
            new[] { "Максим", "25", "Львів" },
            new[] { "Аня", "20", "Харків" }
        };

        foreach (var rowData in rows)
        {
            var tr = new LightElementNode("tr", DisplayType.Block, ClosingType.WithClosing);
            foreach (var cell in rowData)
            {
                var td = new LightElementNode("td", DisplayType.Inline, ClosingType.WithClosing);
                td.AddChild(new LightTextNode(cell));
                tr.AddChild(td);
            }
            tbody.AddChild(tr);
        }

        table.AddChild(tbody);

        Console.WriteLine("=== OuterHTML таблиці ===");
        Console.WriteLine(table.OuterHTML);
        Console.WriteLine($"\nКількість дочірніх елементів table: {table.ChildCount}");
    }
}