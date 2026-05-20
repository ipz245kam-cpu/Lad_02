using System;

// ===== ЗАВДАННЯ 1: ЛАНЦЮЖОК ВІДПОВІДАЛЬНОСТЕЙ =====

abstract class SupportHandler
{
    protected SupportHandler _next;

    public SupportHandler SetNext(SupportHandler next)
    {
        _next = next;
        return next;
    }

    public abstract void Handle();
}

// Рівень 1 — Загальна підтримка
class GeneralSupport : SupportHandler
{
    public override void Handle()
    {
        Console.WriteLine("\n=== Служба підтримки ===");
        Console.WriteLine("1. Технічна проблема");
        Console.WriteLine("2. Питання по оплаті");
        Console.WriteLine("3. Інше");
        Console.Write("Ваш вибір: ");
        string choice = Console.ReadLine();

        if (choice == "1")
        {
            Console.WriteLine("\n[Загальна підтримка]: Переключаємо на технічний відділ...");
            _next?.Handle();
        }
        else if (choice == "2")
        {
            Console.WriteLine("\n[Загальна підтримка]: Переключаємо на фінансовий відділ...");
            new BillingSupport().Handle();
        }
        else
        {
            Console.WriteLine("\n[Загальна підтримка]: Не знайдено відповідного відділу. Починаємо спочатку...");
            Handle();
        }
    }
}

// Рівень 2 — Технічна підтримка
class TechnicalSupport : SupportHandler
{
    public override void Handle()
    {
        Console.WriteLine("\n=== Технічний відділ ===");
        Console.WriteLine("1. Проблема з інтернетом");
        Console.WriteLine("2. Проблема з пристроєм");
        Console.WriteLine("3. Назад");
        Console.Write("Ваш вибір: ");
        string choice = Console.ReadLine();

        if (choice == "1")
        {
            Console.WriteLine("\n[Технічна підтримка]: Переключаємо на мережевого спеціаліста...");
            _next?.Handle();
        }
        else if (choice == "2")
        {
            Console.WriteLine("\n[Технічна підтримка]: Переключаємо на спеціаліста з пристроїв...");
            new DeviceSupport().Handle();
        }
        else
        {
            _next?.Handle();
        }
    }
}

// Рівень 3 — Мережева підтримка
class NetworkSupport : SupportHandler
{
    public override void Handle()
    {
        Console.WriteLine("\n=== Мережевий спеціаліст ===");
        Console.WriteLine("Опишіть проблему з інтернетом:");
        Console.WriteLine("1. Повільний інтернет");
        Console.WriteLine("2. Немає підключення");
        Console.Write("Ваш вибір: ");
        string choice = Console.ReadLine();

        if (choice == "1")
            Console.WriteLine("\n[Мережева підтримка]: Перевірте налаштування роутера. Проблему вирішено!");
        else if (choice == "2")
            Console.WriteLine("\n[Мережева підтримка]: Викликаємо технічного спеціаліста на місце!");
        else
            Console.WriteLine("\n[Мережева підтримка]: Звернення передано старшому спеціалісту.");
    }
}

// Рівень 4 — Підтримка пристроїв
class DeviceSupport : SupportHandler
{
    public override void Handle()
    {
        Console.WriteLine("\n=== Спеціаліст з пристроїв ===");
        Console.WriteLine("1. Телефон");
        Console.WriteLine("2. Комп'ютер");
        Console.Write("Ваш вибір: ");
        string choice = Console.ReadLine();

        if (choice == "1")
            Console.WriteLine("\n[Підтримка пристроїв]: Перезавантажте телефон. Проблему вирішено!");
        else
            Console.WriteLine("\n[Підтримка пристроїв]: Перевірте драйвери. Проблему вирішено!");
    }
}

// Фінансова підтримка
class BillingSupport : SupportHandler
{
    public override void Handle()
    {
        Console.WriteLine("\n=== Фінансовий відділ ===");
        Console.WriteLine("1. Питання по рахунку");
        Console.WriteLine("2. Повернення коштів");
        Console.Write("Ваш вибір: ");
        string choice = Console.ReadLine();

        if (choice == "1")
            Console.WriteLine("\n[Фінансовий відділ]: Рахунок перевірено. Все в порядку!");
        else
            Console.WriteLine("\n[Фінансовий відділ]: Заявку на повернення коштів прийнято!");
    }
}

class Task1_ChainOfResponsibility
{
    public static void Run()
    {
        Console.WriteLine("===== Завдання 1: Ланцюжок відповідальностей =====");

        var general = new GeneralSupport();
        var technical = new TechnicalSupport();
        var network = new NetworkSupport();

        general.SetNext(technical).SetNext(network);

        general.Handle();
    }
}