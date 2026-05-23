using AutoDealer.Domain;

namespace AutoDealer.Application;

public class RaceRewardStrategyFactory
{
    private readonly IRaceRewardStrategy _electricRaceRewardStrategy;
    private readonly IRaceRewardStrategy _iceRaceRewardStrategy;

    public RaceRewardStrategyFactory(IRaceRewardStrategy electricRaceRewardStrategy, IRaceRewardStrategy iceRaceRewardStrategy)
    {
        _electricRaceRewardStrategy = electricRaceRewardStrategy;
        _iceRaceRewardStrategy = iceRaceRewardStrategy;
    }

    public IRaceRewardStrategy Resolve(Vehicle vehicle)
    {
        return vehicle switch
        {
            ElectricVehicle => _electricRaceRewardStrategy,
            IceVehicle => _iceRaceRewardStrategy,
            _ => _iceRaceRewardStrategy
        };
    }
}
