using System;

// ===== ЗАВДАННЯ 2: ДЕКОРАТОР =====

// Базовий інтерфейс героя
interface IHero
{
    string GetName();
    int GetAttack();
    int GetDefense();
    void ShowStats();
}

// Класи героїв
class Warrior : IHero
{
    public string GetName() => "Воїн";
    public int GetAttack() => 20;
    public int GetDefense() => 15;
    public void ShowStats() =>
        Console.WriteLine($"[{GetName()}] Атака: {GetAttack()}, Захист: {GetDefense()}");
}

class Mage : IHero
{
    public string GetName() => "Маг";
    public int GetAttack() => 35;
    public int GetDefense() => 5;
    public void ShowStats() =>
        Console.WriteLine($"[{GetName()}] Атака: {GetAttack()}, Захист: {GetDefense()}");
}

class Palladin : IHero
{
    public string GetName() => "Паладін";
    public int GetAttack() => 25;
    public int GetDefense() => 25;
    public void ShowStats() =>
        Console.WriteLine($"[{GetName()}] Атака: {GetAttack()}, Захист: {GetDefense()}");
}

// Базовий декоратор
abstract class HeroDecorator : IHero
{
    protected IHero _hero;

    public HeroDecorator(IHero hero)
    {
        _hero = hero;
    }

    public virtual string GetName() => _hero.GetName();
    public virtual int GetAttack() => _hero.GetAttack();
    public virtual int GetDefense() => _hero.GetDefense();
    public virtual void ShowStats() =>
        Console.WriteLine($"[{GetName()}] Атака: {GetAttack()}, Захист: {GetDefense()}");
}

// Декоратори — інвентар
class SwordDecorator : HeroDecorator
{
    public SwordDecorator(IHero hero) : base(hero) { }
    public override string GetName() => _hero.GetName() + " + Меч";
    public override int GetAttack() => _hero.GetAttack() + 10;
}

class ArmorDecorator : HeroDecorator
{
    public ArmorDecorator(IHero hero) : base(hero) { }
    public override string GetName() => _hero.GetName() + " + Броня";
    public override int GetDefense() => _hero.GetDefense() + 15;
}

class AmuletDecorator : HeroDecorator
{
    public AmuletDecorator(IHero hero) : base(hero) { }
    public override string GetName() => _hero.GetName() + " + Амулет";
    public override int GetAttack() => _hero.GetAttack() + 5;
    public override int GetDefense() => _hero.GetDefense() + 5;
}

class Task2_Decorator
{
    public static void Run()
    {
        Console.WriteLine("\n===== Завдання 2: Декоратор =====\n");

        // Воїн з мечем і бронею
        IHero warrior = new Warrior();
        warrior.ShowStats();
        warrior = new SwordDecorator(warrior);
        warrior = new ArmorDecorator(warrior);
        warrior.ShowStats();

        Console.WriteLine();

        // Маг з амулетом і мечем
        IHero mage = new Mage();
        mage.ShowStats();
        mage = new AmuletDecorator(mage);
        mage = new SwordDecorator(mage);
        mage.ShowStats();

        Console.WriteLine();

        // Паладін з усім одразу
        IHero palladin = new Palladin();
        palladin.ShowStats();
        palladin = new SwordDecorator(palladin);
        palladin = new ArmorDecorator(palladin);
        palladin = new AmuletDecorator(palladin);
        palladin.ShowStats();
    }
}