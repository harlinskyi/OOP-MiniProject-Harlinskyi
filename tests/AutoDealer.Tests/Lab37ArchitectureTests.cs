using AutoDealer.Application;
using AutoDealer.Domain;
using AutoDealer.Infrastructure.Persistence;

namespace AutoDealer.Tests;

public sealed class Lab37ArchitectureTests
{
    [Fact]
    public async Task RepositoryMetricsDecorator_ShouldTrackCalls()
    {
        var path = CreateTempFilePath();
        try
        {
            var inner = new InMemoryPlayerRepository(path);
            var decorator = new RepositoryMetricsDecorator(inner);

            await decorator.LoadAsync();

            var player = new Player("Tester", 500000m);
            await decorator.SaveAsync(player);
            _ = await decorator.GetByIdAsync(player.Id);
            _ = await decorator.GetAllAsync();

            var snapshot = decorator.GetSnapshot();
            Assert.Equal(1, snapshot.LoadCalls);
            Assert.Equal(1, snapshot.SaveCalls);
            Assert.Equal(1, snapshot.GetByIdCalls);
            Assert.Equal(1, snapshot.GetAllCalls);
            Assert.True(snapshot.TotalElapsedMilliseconds >= 0);
        }
        finally
        {
            DeleteTempPath(path);
        }
    }

    [Fact]
    public async Task InMemoryRaceAnalyticsObserver_ShouldAggregateEvents()
    {
        var observer = new InMemoryRaceAnalyticsObserver();
        var player = new Player("Tester", 200000m);
        var vehicle = new IceVehicle("Megane", 90000m, 1800);

        await observer.OnRaceCompletedAsync(new RaceCompletedEvent(player, vehicle, 1200m, DateTime.UtcNow));
        await observer.OnRaceCompletedAsync(new RaceCompletedEvent(player, vehicle, 1800m, DateTime.UtcNow));

        Assert.Equal(2, observer.TotalRaces);
        Assert.Equal(3000m, observer.TotalPrize);
        Assert.Equal(2, observer.GetLatest(2).Count);
    }

    [Fact]
    public async Task GameEngineService_ShouldNotifyObserver_OnSuccessfulRace()
    {
        var path = CreateTempFilePath();
        try
        {
            var repository = new InMemoryPlayerRepository(path);
            var player = new Player("Tester", 400000m);
            var vehicle = new IceVehicle("Megane", 90000m, 1800);
            player.BuyVehicle(vehicle);
            await repository.SaveAsync(player);

            var observer = new InMemoryRaceAnalyticsObserver();
            var service = new GameEngineService(
                repository,
                new RaceRewardStrategyFactory(new ElectricRaceRewardStrategy(), new IceRaceRewardStrategy()),
                new[] { observer });

            var result = await service.ParticipateInRaceAsync(player.Id, vehicle.Id);

            Assert.True(result.IsSuccess);
            Assert.Equal(1, observer.TotalRaces);
            Assert.True(observer.TotalPrize > 0);
        }
        finally
        {
            DeleteTempPath(path);
        }
    }

    private static string CreateTempFilePath()
    {
        var tempDirectory = Path.Combine(Path.GetTempPath(), "autodealer-lab37-tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDirectory);
        return Path.Combine(tempDirectory, "players.json");
    }

    private static void DeleteTempPath(string filePath)
    {
        var directory = Path.GetDirectoryName(filePath);
        if (directory != null && Directory.Exists(directory))
        {
            Directory.Delete(directory, true);
        }
    }
}
