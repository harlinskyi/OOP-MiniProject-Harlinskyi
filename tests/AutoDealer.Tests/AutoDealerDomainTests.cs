using AutoDealer.Domain;
using AutoDealer.Application;
using AutoDealer.Infrastructure.Persistence;
using Xunit;

namespace AutoDealer.Tests;

public class AutoDealerDomainTests
{
    [Fact]
    public void Vehicle_Should_CalculateCorrectPriceWithParts_ForIceVehicle()
    {
        var car = new IceVehicle("Megane", 200000, 1600);
        var part = new Part("Турбо", 20000, 1.5m);

        car.InstallPart(part);

        var expectedPrice = 200000 + (20000 * 1.5m) + (1600 * 0.1m);
        Assert.Equal(expectedPrice, car.CalculateMarketValue());
    }

    [Fact]
    public void Vehicle_Should_ThrowException_WhenInstallingDuplicatePart()
    {
        var car = new IceVehicle("Megane", 200000, 1600);
        var part1 = new Part("ЧипТюнінг", 10000, 1.2m);
        var part2 = new Part("ЧипТюнінг", 12000, 1.3m);

        car.InstallPart(part1);
        Assert.Throws<InvalidOperationException>(() => car.InstallPart(part2));
    }

    [Fact]
    public void Player_Should_ReduceBalance_UponBuyingCar()
    {
        var player = new Player("Тест", 100000);
        var car = new IceVehicle("Тачка", 40000, 1400);

        player.BuyVehicle(car);

        Assert.Equal(60000, player.Balance);
        Assert.Single(player.Garage);
    }

    [Fact]
    public void Player_Should_ThrowException_IfInsufficentFundsToUpgrade()
    {
        var player = new Player("Бідний Гравець", 5000);
        var car = new IceVehicle("Тачка", 4000, 1400);
        player.BuyVehicle(car); // Залишок 1000
        var expensivePart = new Part("Диски ВБ", 3000, 1.1m);

        Assert.Throws<InvalidOperationException>(() => player.UpgradeVehicle(car.Id, expensivePart));
    }

    [Fact]
    public void ElectricVehicle_Should_ScalePriceBasedOnSoh()
    {
        var ev = new ElectricVehicle("Leaf", 100000, 80); // 80% SOH

        var price = ev.CalculateMarketValue();

        Assert.Equal(80000, price);
    }

    [Fact]
    public void Vehicle_Should_Throw_WhenInstallingIncompatiblePartForEv()
    {
        var ev = new ElectricVehicle("Leaf", 100000, 85);
        var turbo = new Part("Турбо Stage 2", 12000, 1.2m);

        Assert.Throws<InvalidOperationException>(() => ev.InstallPart(turbo));
    }

    [Fact]
    public void Vehicle_Should_Throw_WhenInstallingIncompatiblePartForIce()
    {
        var ice = new IceVehicle("Megane", 200000, 1600);
        var battery = new Part("Нова батарея", 50000, 1.3m);

        Assert.Throws<InvalidOperationException>(() => ice.InstallPart(battery));
    }

    [Fact]
    public void Vehicle_Should_Throw_WhenInstalledPartsLimitExceeded()
    {
        var ice = new IceVehicle("Megane", 200000, 1600);
        ice.InstallPart(new Part("Part1", 1000, 1.1m));
        ice.InstallPart(new Part("Part2", 1000, 1.1m));
        ice.InstallPart(new Part("Part3", 1000, 1.1m));
        ice.InstallPart(new Part("Part4", 1000, 1.1m));
        ice.InstallPart(new Part("Part5", 1000, 1.1m));

        Assert.Throws<InvalidOperationException>(() => ice.InstallPart(new Part("Part6", 1000, 1.1m)));
    }

    [Fact]
    public async Task GameEngine_Should_BlockPremiumPart_WhenPerformanceTooLow()
    {
        var repo = new InMemoryPlayerRepository(Path.GetTempFileName());
        var player = new Player("Тест", 50000m);
        var car = new IceVehicle("LowPower", 20000m, 1000);
        player.BuyVehicle(car);
        await repo.SaveAsync(player);

        var service = CreateGameEngine(repo);
        var result = await service.TryUpgradeVehicleAsync(player.Id, car.Id, "Преміум деталь", 10000m, 1.6m);

        Assert.False(result.IsSuccess);
        Assert.Contains("Преміум-деталі", result.Message);
    }

    [Fact]
    public async Task GameEngine_Should_ApplyLoyaltyDiscount_AfterThreeRaces()
    {
        var repo = new InMemoryPlayerRepository(Path.GetTempFileName());
        var player = new Player("Тест", 120000m);
        var car = new IceVehicle("Megane", 30000m, 2000);
        player.BuyVehicle(car);
        player.RegisterRaceCompleted();
        player.RegisterRaceCompleted();
        player.RegisterRaceCompleted();
        await repo.SaveAsync(player);

        var service = CreateGameEngine(repo);
        var beforeBalance = player.Balance;
        var result = await service.TryUpgradeVehicleAsync(player.Id, car.Id, "UpgradeX", 10000m, 1.2m);

        Assert.True(result.IsSuccess);
        Assert.Equal(beforeBalance - 9000m, player.Balance);
    }

    [Fact]
    public async Task GameEngine_Should_SellVehicle_WithCommission()
    {
        var repo = new InMemoryPlayerRepository(Path.GetTempFileName());
        var player = new Player("Тест", 300000m);
        var car = new IceVehicle("Megane", 100000m, 1600);
        player.BuyVehicle(car);
        await repo.SaveAsync(player);

        var service = CreateGameEngine(repo);
        var result = await service.TrySellVehicleAsync(player.Id, car.Id);

        Assert.True(result.IsSuccess);
        Assert.Empty(player.Garage);
        Assert.True(result.Earned > 0m);
    }

    [Fact]
    public async Task QueryService_Should_ReturnVehicleCountByType()
    {
        var repo = new InMemoryPlayerRepository(Path.GetTempFileName());
        var player = new Player("Тест", 1000000m);
        player.BuyVehicle(new IceVehicle("ICE-1", 100000m, 1600));
        player.BuyVehicle(new ElectricVehicle("EV-1", 120000m, 80));
        await repo.SaveAsync(player);

        var service = new GarageQueryService(repo);
        var grouped = await service.GetVehicleCountByTypeAsync(player.Id);

        Assert.Equal(1, grouped["ICE"]);
        Assert.Equal(1, grouped["EV"]);
    }

    [Fact]
    public async Task QueryService_Should_ReturnAggregateStatistics()
    {
        var repo = new InMemoryPlayerRepository(Path.GetTempFileName());
        var player = new Player("Тест", 1000000m);
        player.BuyVehicle(new IceVehicle("ICE-1", 100000m, 1600));
        player.BuyVehicle(new ElectricVehicle("EV-1", 200000m, 80));
        await repo.SaveAsync(player);

        var service = new GarageQueryService(repo);
        var stats = await service.GetStatisticsAsync(player.Id);

        Assert.Equal(2, stats.VehiclesCount);
        Assert.True(stats.AverageMarketValue > 0m);
        Assert.True(stats.MaxMarketValue >= stats.MinMarketValue);
    }

    [Fact]
    public async Task QueryService_Should_BuildPortfolioEntries_ForPlayerGarage()
    {
        var repo = new InMemoryPlayerRepository(Path.GetTempFileName());
        var player = new Player("Тест", 1500000m);
        var ice = new IceVehicle("ICE-Portfolio", 200000m, 1800);
        ice.InstallPart(new Part("Sport Filter", 15000m, 1.2m));
        var ev = new ElectricVehicle("EV-Portfolio", 260000m, 90);

        player.BuyVehicle(ice);
        player.BuyVehicle(ev);
        await repo.SaveAsync(player);

        var service = new GarageQueryService(repo);
        var portfolio = await service.GetPortfolioEntriesAsync(player.Id);

        Assert.Equal(2, portfolio.Count);
        Assert.All(portfolio, x => Assert.NotEqual(Guid.Empty, x.VehicleId));
        Assert.All(portfolio, x => Assert.False(string.IsNullOrWhiteSpace(x.Model)));
    }

    [Fact]
    public async Task QueryService_Should_ReturnUpgradeCandidates_BasedOnPortfolio()
    {
        var repo = new InMemoryPlayerRepository(Path.GetTempFileName());
        var player = new Player("Тест", 1800000m);
        var candidate = new IceVehicle("Candidate-ICE", 220000m, 1400);
        candidate.InstallPart(new Part("Chip", 20000m, 1.25m));
        var highPerf = new IceVehicle("HighPerf-ICE", 250000m, 5200);

        player.BuyVehicle(candidate);
        player.BuyVehicle(highPerf);
        await repo.SaveAsync(player);

        var service = new GarageQueryService(repo);
        var candidates = await service.GetUpgradeCandidatesAsync(player.Id, 3);

        Assert.NotEmpty(candidates);
        Assert.Contains(candidates, x => x.Model == "Candidate-ICE");
        Assert.DoesNotContain(candidates, x => x.Model == "HighPerf-ICE");
    }

    [Fact]
    public async Task QueryService_Should_BuildReinvestmentPlan_FromCandidates()
    {
        var repo = new InMemoryPlayerRepository(Path.GetTempFileName());
        var player = new Player("Тест", 1000000m);
        var v1 = new IceVehicle("Plan-1", 200000m, 1400);
        var v2 = new ElectricVehicle("Plan-2", 280000m, 88);

        player.BuyVehicle(v1);
        player.BuyVehicle(v2);
        await repo.SaveAsync(player);

        var service = new GarageQueryService(repo);
        var plan = await service.BuildReinvestmentPlanAsync(player.Id, 0.25m, 2);

        Assert.True(plan.Budget > 0m);
        Assert.NotEmpty(plan.Recommendations);
        Assert.True(plan.Recommendations.Sum(x => x.RecommendedInvestment) <= plan.Budget);
        Assert.True(plan.UnallocatedBudget >= 0m);
    }

    [Fact]
    public async Task Repository_Should_SaveAndLoad_PlayerFromJson()
    {
        var path = Path.Combine(Path.GetTempPath(), $"autodealer-test-{Guid.NewGuid()}.json");
        var repo = new InMemoryPlayerRepository(path);

        var player = new Player("Persisted", 500000m);
        player.BuyVehicle(new IceVehicle("Megane", 100000m, 1600));
        await repo.SaveAsync(player);

        var secondRepo = new InMemoryPlayerRepository(path);
        var loaded = await secondRepo.LoadAsync();

        Assert.Single(loaded);
        Assert.Equal("Persisted", loaded.First().Name);
        Assert.Single(loaded.First().Garage);
    }

    [Fact]
    public async Task Repository_Should_ReturnEmpty_WhenJsonCorrupted()
    {
        var path = Path.Combine(Path.GetTempPath(), $"autodealer-corrupted-{Guid.NewGuid()}.json");
        await File.WriteAllTextAsync(path, "{invalid-json}");
        var repo = new InMemoryPlayerRepository(path);

        var loaded = await repo.LoadAsync();

        Assert.Empty(loaded);
    }

    private static GameEngineService CreateGameEngine(IPlayerRepository repository)
    {
        var factory = new RaceRewardStrategyFactory(
            new ElectricRaceRewardStrategy(),
            new IceRaceRewardStrategy());

        return new GameEngineService(repository, factory);
    }
}