namespace TransportSystem.Interfaces;

public interface ITransportComponent
{
    string GetName();
    void DisplayInfo(int depth = 0);
    decimal GetTotalPassengerCapacity();
    TimeSpan GetEstimatedTravelTime();
}