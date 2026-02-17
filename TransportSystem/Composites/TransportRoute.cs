using TransportSystem.Interfaces;

namespace TransportSystem.Composites;

public class TransportRoute : ITransportComponent
{
    private string _routeName;
    private List<ITransportComponent> _transportUnits = new List<ITransportComponent>();

    public TransportRoute(string routeName)
    {
        _routeName = routeName;
    }

    public string GetName() => $"Маршрут: {_routeName}";

    public void DisplayInfo(int depth = 0)
    {
        string indent = new string(' ', depth * 3);
        Console.WriteLine($"{indent}🔄 {GetName()}");
        Console.WriteLine($"{indent}   Общая вместимость: {GetTotalPassengerCapacity()} чел.");
        Console.WriteLine($"{indent}   Общее время в пути: {GetEstimatedTravelTime():hh\\:mm}");
        Console.WriteLine($"{indent}   Состав маршрута:");

        foreach (var unit in _transportUnits)
        {
            unit.DisplayInfo(depth + 1);
        }
    }

    public decimal GetTotalPassengerCapacity()
    {
        return _transportUnits.Sum(unit => unit.GetTotalPassengerCapacity());
    }

    public TimeSpan GetEstimatedTravelTime()
    {

        if (_transportUnits.Count == 0)
            return TimeSpan.Zero;

        return _transportUnits.Max(unit => unit.GetEstimatedTravelTime());
    }

    public void Add(ITransportComponent component)
    {
        _transportUnits.Add(component);
        Console.WriteLine($"  + Добавлен {component.GetName()} в маршрут {_routeName}");
    }

    public void Remove(ITransportComponent component)
    {
        _transportUnits.Remove(component);
        Console.WriteLine($"  - Удален {component.GetName()} из маршрута {_routeName}");
    }

    public ITransportComponent GetChild(int index)
    {
        if (index >= 0 && index < _transportUnits.Count)
            return _transportUnits[index];
        return null;
    }
}