namespace QuantumRadar.Models;

public class Violation
{
    public string ViolationRuleName { get; }
    public string PlateNumber { get; }
    public string RuleBroken { get; }
    public decimal FineAmount { get; }

    public Violation(string violationRuleName, string plateNumber, string ruleBroken, decimal fineAmount)
    {
        this.ViolationRuleName = violationRuleName;
        this.PlateNumber = plateNumber;
        this.RuleBroken = ruleBroken;
        this.FineAmount = fineAmount;
    }
}