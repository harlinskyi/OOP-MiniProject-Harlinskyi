namespace AutoDealer.Domain;

public class ElectricVehicle : Vehicle
{
    public int BatteryStateOfHealth { get; } // SOH у відсотках

    public ElectricVehicle(string model, decimal basePrice, int batterySoh) : base(model, basePrice)
    {
        if (batterySoh is < 0 or > 100) throw new ArgumentException("SOH має бути між 0 та 100.");
        BatteryStateOfHealth = batterySoh;
    }

    public override decimal CalculateMarketValue()
    {
        // Електромобіль сильно залежить від стану батареї
        decimal partsBonus = InstalledParts.Sum(p => p.Cost * p.ValueMultiplier);
        return (BasePrice * (BatteryStateOfHealth / 100.0m)) + partsBonus;
    }

    public override double GetPerformanceScore()
    {
        // Електромобіль має миттєвий крутний момент, але ефективність падає, якщо низький SOH
        double partsBonus = InstalledParts.Count * 2.0;
        return (2.0 * (BatteryStateOfHealth / 100.0)) + partsBonus;
    }
}