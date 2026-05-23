using AutoDealer.Application;
using AutoDealer.Domain;
using AutoDealer.Infrastructure.Persistence;

namespace AutoDealer.Tests;

public class GameEngineResultUnitTests
{
    [Fact]
    public async Task UpgradeVehicleAsync_ShouldFail_WhenPlayerNotFound()
    {
        var repository = new InMemoryPlayerRepository(Path.GetTempFileName());
        var service = CreateGameEngine(repository);

        var result = await service.UpgradeVehicleAsync(Guid.NewGuid(), Guid.NewGuid(), "Chip", 1000m, 1.1m);

        Assert.False(result.IsSuccess);
        Assert.Contains("Гравця не знайдено", result.Message);
    }

    [Fact]
    public async Task UpgradeVehicleAsync_ShouldFail_WhenVehicleNotFound()
    {
        var repository = new InMemoryPlayerRepository(Path.GetTempFileName());
        var player = new Player("Tester", 50000m);
        await repository.SaveAsync(player);
        var service = CreateGameEngine(repository);

        var result = await service.UpgradeVehicleAsync(player.Id, Guid.NewGuid(), "Chip", 1000m, 1.1m);

        Assert.False(result.IsSuccess);
        Assert.Contains("Автомобіль не знайдено", result.Message);
    }

    [Fact]
    public async Task ParticipateInRaceAsync_ShouldFail_WhenInsufficientBalance()
    {
        var repository = new InMemoryPlayerRepository(Path.GetTempFileName());
        var player = new Player("Tester", 500m);
        var vehicle = new IceVehicle("Mini", 400m, 1200);
        player.BuyVehicle(vehicle);
        await repository.SaveAsync(player);
        var service = CreateGameEngine(repository);

        var result = await service.ParticipateInRaceAsync(player.Id, vehicle.Id);

        Assert.False(result.IsSuccess);
        Assert.Contains("Неможливо оплатити внесок", result.Message);
    }

    [Fact]
    public async Task ParticipateInRaceAsync_ShouldReturnPrize_WhenSuccess()
    {
        var repository = new InMemoryPlayerRepository(Path.GetTempFileName());
        var player = new Player("Tester", 100000m);
        var vehicle = new IceVehicle("Megane", 30000m, 2000);
        player.BuyVehicle(vehicle);
        await repository.SaveAsync(player);
        var service = CreateGameEngine(repository);

        var result = await service.ParticipateInRaceAsync(player.Id, vehicle.Id);

        Assert.True(result.IsSuccess);
        Assert.True(result.Value > 0m);
    }

    [Fact]
    public async Task SellVehicleAsync_ShouldFail_WhenVehicleMissing()
    {
        var repository = new InMemoryPlayerRepository(Path.GetTempFileName());
        var player = new Player("Tester", 150000m);
        await repository.SaveAsync(player);
        var service = CreateGameEngine(repository);

        var result = await service.SellVehicleAsync(player.Id, Guid.NewGuid());

        Assert.False(result.IsSuccess);
        Assert.Contains("Автомобіль не знайдено", result.Message);
    }

    [Fact]
    public async Task SellVehicleAsync_ShouldReturnEarnedAmount_WhenSuccess()
    {
        var repository = new InMemoryPlayerRepository(Path.GetTempFileName());
        var player = new Player("Tester", 300000m);
        var vehicle = new IceVehicle("Megane", 100000m, 1600);
        player.BuyVehicle(vehicle);
        await repository.SaveAsync(player);
        var service = CreateGameEngine(repository);

        var result = await service.SellVehicleAsync(player.Id, vehicle.Id);

        Assert.True(result.IsSuccess);
        Assert.True(result.Value > 0m);
    }

    [Fact]
    public async Task UpgradeVehicleAsync_ShouldIncludeDiscountMessage_AfterThreeRaces()
    {
        var repository = new InMemoryPlayerRepository(Path.GetTempFileName());
        var player = new Player("Tester", 120000m);
        var vehicle = new IceVehicle("Megane", 30000m, 2000);
        player.BuyVehicle(vehicle);
        player.RegisterRaceCompleted();
        player.RegisterRaceCompleted();
        player.RegisterRaceCompleted();
        await repository.SaveAsync(player);
        var service = CreateGameEngine(repository);

        var result = await service.UpgradeVehicleAsync(player.Id, vehicle.Id, "UpgradeX", 10000m, 1.2m);

        Assert.True(result.IsSuccess);
        Assert.Contains("знижка лояльності", result.Message);
    }

    private static GameEngineService CreateGameEngine(IPlayerRepository repository)
    {
        var factory = new RaceRewardStrategyFactory(
            new ElectricRaceRewardStrategy(),
            new IceRaceRewardStrategy());

        return new GameEngineService(repository, factory);
    }
}
