using QuantumRadar.Enums;
using QuantumRadar.Models;
using QuantumRadar.Rules.Contracts;

namespace QuantumRadar.Rules;

public class SeatbeltRule : IViolationRule
{
    private const string ViolationRuleName = "SeatbeltRule";
    private const decimal FineAmount = 100m;

    public Violation? Evaluate(RadarReading reading)
    {
        if (reading.SeatbeltStatus == SeatbeltStatus.NotFastened)
        {
            return new Violation(ViolationRuleName, reading.PlateNumber, $"seatbelt not fastened", FineAmount);
        }

        return null;
    }
}