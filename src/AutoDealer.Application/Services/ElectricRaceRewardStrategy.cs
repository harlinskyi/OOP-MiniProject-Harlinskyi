using AutoDealer.Domain;

namespace AutoDealer.Application;

public class ElectricRaceRewardStrategy : IRaceRewardStrategy
{
    public decimal CalculatePrize(Vehicle vehicle)
    {
        var score = (decimal)vehicle.GetPerformanceScore();
        return decimal.Round(18000m * score * 1.15m, 2, MidpointRounding.AwayFromZero);
    }
}
