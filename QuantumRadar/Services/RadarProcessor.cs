using System.Text;
using QuantumRadar.Models;
using QuantumRadar.Rules.Contracts;

namespace QuantumRadar.Services;

public class RadarProcessor
{
    private readonly List<IViolationRule> _rules;

    public RadarProcessor(List<IViolationRule> rules)
    {
        _rules = rules;
    }

    public string Process(RadarReading reading)
    {
        decimal totalFineAmount = 0m;
        foreach (var rule in _rules)
        {
            var violation = rule.Evaluate(reading);
            if (violation is not null)
            {
                totalFineAmount += violation.FineAmount;
            }
        }

        if (totalFineAmount > 0)
        {
            var fineStringBuilder = new StringBuilder();
            fineStringBuilder.Append($"Trafic Fine for car {reading.PlateNumber}\n");
            fineStringBuilder.Append($"Total amount: {totalFineAmount} EGP\n");
            fineStringBuilder.Append("Violations:\n");

            foreach (var rule in _rules)
            {
                var violation = rule.Evaluate(reading);
                if (violation is not null)
                {
                    fineStringBuilder.Append($"- {violation.RuleBroken} : {violation.FineAmount} EGP\n");
                }
            }

            fineStringBuilder.Append('\n');
            return fineStringBuilder.ToString();
        }
        
        return "No violations detected\n";
    }
}