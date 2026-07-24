using QuantumRadar.Models;
using QuantumRadar.Rules.Contracts;

namespace QuantumRadar.Rules;

public class TruckSpeedLimitRule : IViolationRule
{
    private const string ViolationRuleName = "TruckSpeedLimitRule";
    private const int SpeedLimit = 60;
    private const decimal FineAmount = 300m;

    public Violation? Evaluate(RadarReading reading)
    {
        if (reading.Speed > SpeedLimit)
        {
            return new Violation(ViolationRuleName, reading.PlateNumber,
                $"speed of {reading.Speed} exceeded max allowed {SpeedLimit}",
                FineAmount);
        }

        return null;
    }
}