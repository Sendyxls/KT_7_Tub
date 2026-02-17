using TransportSystem.Interfaces;
using TransportSystem.Leafs;
using TransportSystem.Composites;

namespace TransportSystem;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== ТРАНСПОРТНАЯ СИСТЕМА ГОРОДА ===\n");
        Console.WriteLine("Создаем транспортные средства:");
        var bus12 = new Bus("12", 50, 15.5);
        var bus5 = new Bus("5", 45, 12.3);
        var tram7 = new Tram("7", 120, 3, 18.7);
        var taxi1 = new Taxi("Toyota Camry", 4, "Иванов И.И.");
        var taxi2 = new Taxi("Hyundai Solaris", 4, "Петров П.П.");

        Console.WriteLine("\nСоздаем маршруты:");
        var centralRoute = new TransportRoute("Центральный");
        var suburbanRoute = new TransportRoute("Пригородный");

        Console.WriteLine($"\nФормируем {centralRoute.GetName()}:");
        centralRoute.Add(bus12);
        centralRoute.Add(tram7);
        centralRoute.Add(taxi1);

        Console.WriteLine($"\nФормируем {suburbanRoute.GetName()}:");
        suburbanRoute.Add(bus5);
        suburbanRoute.Add(taxi2);

        Console.WriteLine("\nСоздаем главный маршрут города:");
        var mainCityRoute = new TransportRoute("Главный городской маршрут");
        mainCityRoute.Add(centralRoute);
        mainCityRoute.Add(suburbanRoute);
        mainCityRoute.Add(new Bus("25", 40, 8.2));

        Console.WriteLine($"\nУдаляем такси из центрального маршрута:");
        centralRoute.Remove(taxi1);

        Console.WriteLine("\n" + new string('=', 50));
        Console.WriteLine("ИНФОРМАЦИЯ О ТРАНСПОРТНОЙ СИСТЕМЕ");
        Console.WriteLine(new string('=', 50));

        mainCityRoute.DisplayInfo();
        Console.WriteLine("\n" + new string('-', 50));
        Console.WriteLine("СТАТИСТИКА:");
        Console.WriteLine($"Общая пассажировместимость системы: {mainCityRoute.GetTotalPassengerCapacity()} чел.");
        Console.WriteLine($"Максимальное время в пути: {mainCityRoute.GetEstimatedTravelTime():hh\\:mm}");

        Console.WriteLine("\nНажмите любую клавишу для выхода...");
        Console.ReadKey();
    }
}