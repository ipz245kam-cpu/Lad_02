using System;
using System.Collections.Generic;

// ===== ЗАВДАННЯ 3: СПОСТЕРІГАЧ =====

// Тип події
delegate void EventHandler(string eventType, LightElementNode sender);

// Розширюємо LightElementNode з ЛР №3
class LightElementNode2
{
    private string _tagName;
    private Dictionary<string, List<EventHandler>> _eventListeners = new();
    private List<LightNode2> _children = new();

    public LightElementNode2(string tagName)
    {
        _tagName = tagName;
    }

    public void AddEventListener(string eventType, EventHandler handler)
    {
        if (!_eventListeners.ContainsKey(eventType))
            _eventListeners[eventType] = new List<EventHandler>();
        _eventListeners[eventType].Add(handler);
        Console.WriteLine($"[{_tagName}]: Підписка на подію '{eventType}' додана");
    }

    public void RemoveEventListener(string eventType, EventHandler handler)
    {
        if (_eventListeners.ContainsKey(eventType))
            _eventListeners[eventType].Remove(handler);
    }

    public void DispatchEvent(string eventType)
    {
        Console.WriteLine($"[{_tagName}]: Подія '{eventType}' спрацювала!");
        if (_eventListeners.ContainsKey(eventType))
            foreach (var handler in _eventListeners[eventType])
                handler(eventType, null);
    }

    public void AddChild(LightNode2 node) => _children.Add(node);

    public string OuterHTML
    {
        get
        {
            string inner = "";
            foreach (var child in _children)
                inner += child.OuterHTML;
            return $"<{_tagName}>{inner}</{_tagName}>";
        }
    }
}

abstract class LightNode2
{
    public abstract string OuterHTML { get; }
}

class LightTextNode2 : LightNode2
{
    private string _text;
    public LightTextNode2(string text) => _text = text;
    public override string OuterHTML => _text;
}

class Task3_Observer
{
    public static void Run()
    {
        Console.WriteLine("\n===== Завдання 3: Спостерігач =====\n");

        var button = new LightElementNode2("button");
        button.AddChild(new LightTextNode2("Натисни мене"));

        var div = new LightElementNode2("div");
        div.AddChild(new LightTextNode2("Наведи мишку"));

        // Підписка на події
        button.AddEventListener("click", (eventType, sender) =>
            Console.WriteLine($"  -> Обробник 1: кнопку натиснуто!"));

        button.AddEventListener("click", (eventType, sender) =>
            Console.WriteLine($"  -> Обробник 2: аналітика зафіксована!"));

        div.AddEventListener("mouseover", (eventType, sender) =>
            Console.WriteLine($"  -> Обробник: курсор над елементом!"));

        div.AddEventListener("mouseout", (eventType, sender) =>
            Console.WriteLine($"  -> Обробник: курсор покинув елемент!"));

        Console.WriteLine("\n--- Симуляція подій ---");
        button.DispatchEvent("click");
        Console.WriteLine();
        div.DispatchEvent("mouseover");
        div.DispatchEvent("mouseout");

        Console.WriteLine("\n--- HTML ---");
        Console.WriteLine(button.OuterHTML);
        Console.WriteLine(div.OuterHTML);
    }
}