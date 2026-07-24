using QuantumRadar.Models;

namespace QuantumRadar.Rules.Contracts;

public interface IViolationRule
{
    Violation? Evaluate(RadarReading reading);
}