using AutoDealer.Domain;

namespace AutoDealer.Application;

public interface IRaceRewardStrategy
{
    decimal CalculatePrize(Vehicle vehicle);
}
