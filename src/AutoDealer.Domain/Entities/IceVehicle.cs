namespace AutoDealer.Domain;

public class IceVehicle : Vehicle
{
    public int EngineVolumeCc { get; }

    public IceVehicle(string model, decimal basePrice, int engineVolumeCc) : base(model, basePrice)
    {
        if (engineVolumeCc <= 0) throw new ArgumentException("Об'єм двигуна має бути додатним.");
        EngineVolumeCc = engineVolumeCc;
    }

    public override decimal CalculateMarketValue()
    {
        // Розрахунок вартості ДВЗ авто на основі об'єму та встановлених деталей
        decimal partsBonus = InstalledParts.Sum(p => p.Cost * p.ValueMultiplier);
        return BasePrice + partsBonus + (EngineVolumeCc * 0.1m);
    }

    public override double GetPerformanceScore()
    {
        // Базовий бал від об'єму двигуна + бонус від кожної встановленої деталі
        double partsBonus = InstalledParts.Count * 1.5;
        return (EngineVolumeCc / 1000.0) + partsBonus;
    }
}