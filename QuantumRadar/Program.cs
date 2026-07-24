using QuantumRadar.Enums;
using QuantumRadar.Models;
using QuantumRadar.Rules;
using QuantumRadar.Rules.Contracts;
using QuantumRadar.Services;

namespace QuantumRadar;

class Program
{
    static void Main(string[] args)
    {
        var activeRules = new List<IViolationRule>
        {
            new PrivateCarSpeedLimitRule(),
            new SeatbeltRule(),
            new TruckSpeedLimitRule(),
        };

        var reading1 = new RadarReading("ABC123", DateTimeOffset.Now, VehicleType.Truck, 103, SeatbeltStatus.Fastened);
        var reading2 = new RadarReading("ABC456", DateTimeOffset.Now, VehicleType.Truck, 50, SeatbeltStatus.NotFastened);
        var reading3 = new RadarReading("ABC789", DateTimeOffset.Now, VehicleType.Private, 180, SeatbeltStatus.NotFastened);
        var reading4 = new RadarReading("ABC963", DateTimeOffset.Now, VehicleType.Private, 40, SeatbeltStatus.Fastened);
        
        var radarProcessor = new RadarProcessor(activeRules);
        Console.WriteLine(radarProcessor.Process(reading1));
        Console.WriteLine(radarProcessor.Process(reading2));
        Console.WriteLine(radarProcessor.Process(reading3));
        Console.WriteLine(radarProcessor.Process(reading4));
    }
}