using QuantumRadar.Enums;

namespace QuantumRadar.Models;

public class RadarReading
{
    public string PlateNumber { get; }
    public DateTimeOffset Date { get; }
    public VehicleType CarType { get; }
    public int Speed { get; }
    public SeatbeltStatus SeatbeltStatus { get; }

    public RadarReading(string plateNumber, DateTimeOffset date, VehicleType carType, int speed, SeatbeltStatus seatbeltStatus)
    {
        this.PlateNumber = plateNumber;
        this.Date = date;
        this.CarType = carType;
        this.Speed = speed;
        this.SeatbeltStatus = seatbeltStatus;
    }
}