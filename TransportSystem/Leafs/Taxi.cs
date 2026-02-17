using TransportSystem.Interfaces;

namespace TransportSystem.Leafs;

public class Taxi : ITransportComponent
{
    private string _carModel;
    private int _passengerCapacity;
    private string _driverName;

    public Taxi(string carModel, int passengerCapacity, string driverName)
    {
        _carModel = carModel;
        _passengerCapacity = passengerCapacity;
        _driverName = driverName;
    }

    public string GetName() => $"Такси {_carModel}";

    public void DisplayInfo(int depth = 0)
    {
        string indent = new string(' ', depth * 3);
        Console.WriteLine($"{indent}{GetName()}");
        Console.WriteLine($"{indent}   Вместимость: {_passengerCapacity} чел.");
        Console.WriteLine($"{indent}   Водитель: {_driverName}");
        Console.WriteLine($"{indent}   Готовность: Мгновенно");
    }

    public decimal GetTotalPassengerCapacity()
    {
        return _passengerCapacity;
    }

    public TimeSpan GetEstimatedTravelTime()
    {

        return TimeSpan.FromMinutes(15);
    }
}