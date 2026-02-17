using TransportSystem.Interfaces;

namespace TransportSystem.Leafs;

public class Tram : ITransportComponent
{
    private string _routeNumber;
    private int _passengerCapacity;
    private int _wagonCount;
    private double _routeLength;

    public Tram(string routeNumber, int passengerCapacity, int wagonCount, double routeLength)
    {
        _routeNumber = routeNumber;
        _passengerCapacity = passengerCapacity;
        _wagonCount = wagonCount;
        _routeLength = routeLength;
    }

    public string GetName() => $"Трамвай {_routeNumber}";

    public void DisplayInfo(int depth = 0)
    {
        string indent = new string(' ', depth * 3);
        Console.WriteLine($"{indent}{GetName()}");
        Console.WriteLine($"{indent}   Вместимость: {_passengerCapacity} чел. (вагонов: {_wagonCount})");
        Console.WriteLine($"{indent}   Длина маршрута: {_routeLength} км");
        Console.WriteLine($"{indent}   Время в пути: {GetEstimatedTravelTime():hh\\:mm}");
    }

    public decimal GetTotalPassengerCapacity()
    {
        return _passengerCapacity;
    }

    public TimeSpan GetEstimatedTravelTime()
    {

        double averageSpeed = 20;
        double hours = _routeLength / averageSpeed;
        return TimeSpan.FromHours(hours);
    }
}