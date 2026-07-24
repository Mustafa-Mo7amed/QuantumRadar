using System.Text;
using QuantumRadar.Models;
using QuantumRadar.Rules.Contracts;

namespace QuantumRadar.Services;

public class RadarProcessor
{
    private readonly List<IViolationRule> _rules;
    private List<KeyValuePair<string, decimal>> _fines;
    private Dictionary<string, int> _violations;

    public RadarProcessor(List<IViolationRule> rules)
    {
        _rules = rules;
        _fines = new List<KeyValuePair<string, decimal>>();
        _violations = new Dictionary<string, int>();
    }

    public void Process(RadarReading reading)
    {
        decimal totalFineAmount = 0m;
        foreach (var rule in _rules)
        {
            var violation = rule.Evaluate(reading);
            if (violation is not null)
            {
                totalFineAmount += violation.FineAmount;

                int count = 0;
                if (_violations.TryGetValue(violation.ViolationRuleName, out count))
                {
                    _violations[violation.ViolationRuleName] = count + 1;
                }
                else
                {
                    _violations[violation.ViolationRuleName] = 1;
                }
            }
        }

        if (totalFineAmount > 0)
        {
            var fineStringBuilder = new StringBuilder();
            Console.WriteLine($"Trafic Fine for car {reading.PlateNumber}");
            Console.WriteLine($"Total amount: {totalFineAmount} EGP");
            Console.WriteLine("Violations:");

            foreach (var rule in _rules)
            {
                var violation = rule.Evaluate(reading);
                if (violation is not null)
                {
                    Console.WriteLine($"- {violation.RuleBroken} : {violation.FineAmount} EGP");
                }
            }

            Console.WriteLine();

            _fines.Add(new KeyValuePair<string, decimal>(reading.PlateNumber, totalFineAmount));
        }

        Console.WriteLine("No violations detected");
    }

    public IEnumerable<KeyValuePair<string, decimal>>? GetAllFines()
    {
        return _fines.Count > 0 ? _fines : null;
    }

    public IEnumerable<KeyValuePair<string, int>> GetAllViolations()
    {
        return _violations;
    }
}