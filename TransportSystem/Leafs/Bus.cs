using TransportSystem.Interfaces;

namespace TransportSystem.Leafs;

public class Bus : ITransportComponent
{
    private string _routeNumber;
    private int _passengerCapacity;
    private double _routeLength;

    public Bus(string routeNumber, int passengerCapacity, double routeLength)
    {
        _routeNumber = routeNumber;
        _passengerCapacity = passengerCapacity;
        _routeLength = routeLength;
    }

    public string GetName() => $"Автобус {_routeNumber}";

    public void DisplayInfo(int depth = 0)
    {
        string indent = new string(' ', depth * 3);
        Console.WriteLine($"{indent}{GetName()}");
        Console.WriteLine($"{indent}   Вместимость: {_passengerCapacity} чел.");
        Console.WriteLine($"{indent}   Длина маршрута: {_routeLength} км");
        Console.WriteLine($"{indent}   Время в пути: {GetEstimatedTravelTime():hh\\:mm}");
    }

    public decimal GetTotalPassengerCapacity()
    {
        return _passengerCapacity;
    }

    public TimeSpan GetEstimatedTravelTime()
    {
        double averageSpeed = 25;
        double hours = _routeLength / averageSpeed;
        return TimeSpan.FromHours(hours);
    }
}