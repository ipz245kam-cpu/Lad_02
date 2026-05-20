using System;
using System.Collections.Generic;

// ===== ЗАВДАННЯ 5: МЕМЕНТО =====

// Документ
class TextDocument
{
    public string Content { get; set; }

    public TextDocument(string content)
    {
        Content = content;
    }
}

// Мементо — збережений стан
class TextMemento
{
    public string Content { get; }
    public DateTime SavedAt { get; }

    public TextMemento(string content)
    {
        Content = content;
        SavedAt = DateTime.Now;
    }
}

// Текстовий редактор
class TextEditor
{
    private TextDocument _document;
    private List<TextMemento> _history = new List<TextMemento>();

    public TextEditor(string initialContent)
    {
        _document = new TextDocument(initialContent);
    }

    public void Type(string text)
    {
        _document.Content += text;
        Console.WriteLine($"[Редактор]: Додано текст. Поточний вміст: \"{_document.Content}\"");
    }

    public void Save()
    {
        _history.Add(new TextMemento(_document.Content));
        Console.WriteLine($"[Редактор]: Збережено стан #{_history.Count}: \"{_document.Content}\"");
    }

    public void Undo()
    {
        if (_history.Count == 0)
        {
            Console.WriteLine("[Редактор]: Немає збережених станів для відновлення!");
            return;
        }

        var lastMemento = _history[_history.Count - 1];
        _history.RemoveAt(_history.Count - 1);
        _document.Content = lastMemento.Content;
        Console.WriteLine($"[Редактор]: Відновлено стан від {lastMemento.SavedAt:HH:mm:ss}: \"{_document.Content}\"");
    }

    public void ShowCurrentContent()
    {
        Console.WriteLine($"[Редактор]: Поточний вміст: \"{_document.Content}\"");
    }
}

class Task5_Memento
{
    public static void Run()
    {
        Console.WriteLine("\n===== Завдання 5: Мементо =====\n");

        var editor = new TextEditor("Привіт");

        editor.ShowCurrentContent();
        editor.Save();

        editor.Type(", світ!");
        editor.Save();

        editor.Type(" Як справи?");
        editor.Save();

        editor.Type(" Додатковий текст...");
        editor.ShowCurrentContent();

        Console.WriteLine("\n--- Скасування змін ---");
        editor.Undo();
        editor.Undo();
        editor.Undo();
        editor.Undo(); // спроба скасувати коли немає станів
    }
}