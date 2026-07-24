using QuantumRadar.Models;
using QuantumRadar.Rules.Contracts;

namespace QuantumRadar.Rules;

public class PrivateCarSpeedLimitRule : IViolationRule
{
    private const string ViolationRuleName = "PrivateCarSpeedLimitRule";
    private const int SpeedLimit = 80;
    private const decimal FineAmount = 300;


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