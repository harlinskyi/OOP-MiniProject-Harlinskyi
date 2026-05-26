namespace AutoDealer.Domain;

public class ElectricVehicle : Vehicle
{
    public int BatteryStateOfHealth { get; } // SOH у відсотках

    public ElectricVehicle(string model, decimal basePrice, int batterySoh, Guid? id = null) : base(model, basePrice, id)
    {
        if (batterySoh is < 0 or > 100) throw new ArgumentException("SOH має бути між 0 та 100.");
        BatteryStateOfHealth = batterySoh;
    }

    protected override bool CanInstallPart(string partName)
    {
        return !partName.Contains("Турбо", StringComparison.OrdinalIgnoreCase);
    }

    public override decimal CalculateMarketValue()
    {
        return (BasePrice * (BatteryStateOfHealth / 100.0m)) + CalculateTuningValue();
    }

    public override double GetPerformanceScore()
    {
        double partsBonus = InstalledParts.Count * 2.0;
        return (2.0 * (BatteryStateOfHealth / 100.0)) + partsBonus;
    }
}