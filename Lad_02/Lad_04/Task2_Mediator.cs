using System;
using System.Collections.Generic;

// ===== ЗАВДАННЯ 2: ПОСЕРЕДНИК =====

// Інтерфейс посередника
interface ICommandCentre
{
    void RequestLanding(Aircraft aircraft);
    void RequestTakeoff(Aircraft aircraft);
    void NotifyRunwayFree(Runway runway);
}

// Літак — знає лише про CommandCentre
class Aircraft
{
    private ICommandCentre _commandCentre;
    public string Name { get; }

    public Aircraft(string name, ICommandCentre commandCentre)
    {
        Name = name;
        _commandCentre = commandCentre;
    }

    public void Land()
    {
        Console.WriteLine($"[{Name}]: Запит на посадку...");
        _commandCentre.RequestLanding(this);
    }

    public void Takeoff()
    {
        Console.WriteLine($"[{Name}]: Запит на зліт...");
        _commandCentre.RequestTakeoff(this);
    }

    public void NotifyLanded()
    {
        Console.WriteLine($"[{Name}]: Посадка виконана успішно!");
    }

    public void NotifyTakenOff()
    {
        Console.WriteLine($"[{Name}]: Зліт виконано успішно!");
    }

    public void NotifyWaiting()
    {
        Console.WriteLine($"[{Name}]: Злітна смуга зайнята, чекаю...");
    }
}

// Злітна смуга — знає лише про CommandCentre
class Runway
{
    private ICommandCentre _commandCentre;
    public string Name { get; }
    public bool IsOccupied { get; private set; }

    public Runway(string name, ICommandCentre commandCentre)
    {
        Name = name;
        _commandCentre = commandCentre;
        IsOccupied = false;
    }

    public void Occupy(string aircraftName)
    {
        IsOccupied = true;
        Console.WriteLine($"[{Name}]: Зайнята літаком {aircraftName}");
    }

    public void Free()
    {
        IsOccupied = false;
        Console.WriteLine($"[{Name}]: Звільнена!");
        _commandCentre.NotifyRunwayFree(this);
    }
}

// Командний центр — Посередник
class CommandCentre : ICommandCentre
{
    private List<Runway> _runways = new List<Runway>();
    private Queue<(Aircraft, string)> _waitingQueue = new Queue<(Aircraft, string)>();

    public void AddRunway(Runway runway)
    {
        _runways.Add(runway);
    }

    public void RequestLanding(Aircraft aircraft)
    {
        var freeRunway = _runways.Find(r => !r.IsOccupied);
        if (freeRunway != null)
        {
            freeRunway.Occupy(aircraft.Name);
            aircraft.NotifyLanded();
            freeRunway.Free();
        }
        else
        {
            aircraft.NotifyWaiting();
            _waitingQueue.Enqueue((aircraft, "land"));
        }
    }

    public void RequestTakeoff(Aircraft aircraft)
    {
        var freeRunway = _runways.Find(r => !r.IsOccupied);
        if (freeRunway != null)
        {
            freeRunway.Occupy(aircraft.Name);
            aircraft.NotifyTakenOff();
            freeRunway.Free();
        }
        else
        {
            aircraft.NotifyWaiting();
            _waitingQueue.Enqueue((aircraft, "takeoff"));
        }
    }

    public void NotifyRunwayFree(Runway runway)
    {
        if (_waitingQueue.Count > 0)
        {
            var (aircraft, action) = _waitingQueue.Dequeue();
            Console.WriteLine($"[CommandCentre]: Смуга {runway.Name} вільна, дозволяємо {aircraft.Name}");
            if (action == "land") RequestLanding(aircraft);
            else RequestTakeoff(aircraft);
        }
    }
}

class Task2_Mediator
{
    public static void Run()
    {
        Console.WriteLine("\n===== Завдання 2: Посередник =====\n");

        var centre = new CommandCentre();
        var runway1 = new Runway("Смуга-1", centre);
        centre.AddRunway(runway1);

        var plane1 = new Aircraft("Boeing-737", centre);
        var plane2 = new Aircraft("Airbus-320", centre);
        var plane3 = new Aircraft("Antonov-26", centre);

        plane1.Land();
        Console.WriteLine();
        plane2.Land();
        Console.WriteLine();
        plane3.Takeoff();
    }
}