namespace QuantumRadar.Models;

public class Violation
{
    public string PlateNumber { get; }
    public string RuleBroken { get; }
    public decimal FineAmount { get; }

    public Violation(string plateNumber, string ruleBroken, decimal fineAmount)
    {
        this.PlateNumber = plateNumber;
        this.RuleBroken = ruleBroken;
        this.FineAmount = fineAmount;
    }
}