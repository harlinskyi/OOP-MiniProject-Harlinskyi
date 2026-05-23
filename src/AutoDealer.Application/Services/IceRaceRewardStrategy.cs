using AutoDealer.Domain;

namespace AutoDealer.Application;

public class IceRaceRewardStrategy : IRaceRewardStrategy
{
    public decimal CalculatePrize(Vehicle vehicle)
    {
        var score = (decimal)vehicle.GetPerformanceScore();
        return decimal.Round(20000m * score, 2, MidpointRounding.AwayFromZero);
    }
}
