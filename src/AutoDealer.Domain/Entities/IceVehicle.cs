namespace AutoDealer.Domain;

public class IceVehicle : Vehicle
{
    public int EngineVolumeCc { get; }

    public IceVehicle(string model, decimal basePrice, int engineVolumeCc, Guid? id = null) : base(model, basePrice, id)
    {
        if (engineVolumeCc <= 0) throw new ArgumentException("Об'єм двигуна має бути додатним.");
        EngineVolumeCc = engineVolumeCc;
    }

    protected override bool CanInstallPart(string partName)
    {
        return !partName.Contains("батарея", StringComparison.OrdinalIgnoreCase);
    }

    public override decimal CalculateMarketValue()
    {
        return BasePrice + CalculateTuningValue() + (EngineVolumeCc * 0.1m);
    }

    public override double GetPerformanceScore()
    {
        double partsBonus = InstalledParts.Count * 1.5;
        return (EngineVolumeCc / 1000.0) + partsBonus;
    }
}