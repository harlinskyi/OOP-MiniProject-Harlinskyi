using AutoDealer.Application;
using AutoDealer.Domain;
using AutoDealer.Infrastructure.Persistence;

namespace AutoDealer.Tests;

public sealed class PersistenceIntegrationTests
{
    [Fact]
    public async Task Repository_SaveLoad_ShouldPreservePlayerState()
    {
        var path = CreateTempFilePath();
        try
        {
            var repository = new InMemoryPlayerRepository(path);
            var player = new Player("Persisted", 500000m);
            var vehicle = new ElectricVehicle("ID.3", 150000m, 92);
            vehicle.InstallPart(new Part("Нова батарея", 70000m, 1.2m));
            player.BuyVehicle(vehicle);
            player.RegisterRaceCompleted();
            player.RegisterRaceCompleted();

            await repository.SaveAsync(player);

            var secondRepository = new InMemoryPlayerRepository(path);
            var loaded = await secondRepository.LoadAsync();
            var loadedPlayer = Assert.Single(loaded);

            Assert.Equal(player.Id, loadedPlayer.Id);
            Assert.Equal(2, loadedPlayer.RacesCompleted);
            Assert.Single(loadedPlayer.Garage);
            Assert.Single(loadedPlayer.Garage.First().InstalledParts);
        }
        finally
        {
            DeleteTempFile(path);
        }
    }

    [Fact]
    public async Task Repository_Load_ShouldReturnEmpty_WhenFileMissing()
    {
        var path = CreateTempFilePath();
        try
        {
            var repository = new InMemoryPlayerRepository(path);
            var loaded = await repository.LoadAsync();

            Assert.Empty(loaded);
        }
        finally
        {
            DeleteTempFile(path);
        }
    }

    [Fact]
    public async Task Repository_Load_ShouldReturnEmpty_WhenJsonCorrupted()
    {
        var path = CreateTempFilePath();
        try
        {
            await File.WriteAllTextAsync(path, "{broken-json}");
            var repository = new InMemoryPlayerRepository(path);

            var loaded = await repository.LoadAsync();

            Assert.Empty(loaded);
        }
        finally
        {
            DeleteTempFile(path);
        }
    }

    [Fact]
    public async Task Service_Upgrade_ShouldPersistInstalledPart()
    {
        var path = CreateTempFilePath();
        try
        {
            var setupRepository = new InMemoryPlayerRepository(path);
            var player = new Player("Tester", 200000m);
            var vehicle = new IceVehicle("Megane", 70000m, 1600);
            player.BuyVehicle(vehicle);
            await setupRepository.SaveAsync(player);

            var service = CreateGameEngine(setupRepository);
            var result = await service.UpgradeVehicleAsync(player.Id, vehicle.Id, "Sport Filter", 10000m, 1.2m);
            Assert.True(result.IsSuccess);

            var reloadRepository = new InMemoryPlayerRepository(path);
            var loadedPlayers = await reloadRepository.LoadAsync();
            var loadedPlayer = Assert.Single(loadedPlayers);
            var loadedVehicle = Assert.Single(loadedPlayer.Garage);
            Assert.Single(loadedVehicle.InstalledParts);
        }
        finally
        {
            DeleteTempFile(path);
        }
    }

    [Fact]
    public async Task Service_Race_ShouldPersistRaceCounter()
    {
        var path = CreateTempFilePath();
        try
        {
            var setupRepository = new InMemoryPlayerRepository(path);
            var player = new Player("Tester", 300000m);
            var vehicle = new IceVehicle("Megane", 90000m, 2000);
            player.BuyVehicle(vehicle);
            await setupRepository.SaveAsync(player);

            var service = CreateGameEngine(setupRepository);
            var result = await service.ParticipateInRaceAsync(player.Id, vehicle.Id);
            Assert.True(result.IsSuccess);

            var reloadRepository = new InMemoryPlayerRepository(path);
            var loadedPlayers = await reloadRepository.LoadAsync();
            var loadedPlayer = Assert.Single(loadedPlayers);
            Assert.Equal(1, loadedPlayer.RacesCompleted);
        }
        finally
        {
            DeleteTempFile(path);
        }
    }

    [Fact]
    public async Task Service_Sell_ShouldPersistGarageRemoval()
    {
        var path = CreateTempFilePath();
        try
        {
            var setupRepository = new InMemoryPlayerRepository(path);
            var player = new Player("Tester", 300000m);
            var vehicle = new IceVehicle("Megane", 90000m, 2000);
            player.BuyVehicle(vehicle);
            await setupRepository.SaveAsync(player);

            var service = CreateGameEngine(setupRepository);
            var result = await service.SellVehicleAsync(player.Id, vehicle.Id);
            Assert.True(result.IsSuccess);

            var reloadRepository = new InMemoryPlayerRepository(path);
            var loadedPlayers = await reloadRepository.LoadAsync();
            var loadedPlayer = Assert.Single(loadedPlayers);
            Assert.Empty(loadedPlayer.Garage);
        }
        finally
        {
            DeleteTempFile(path);
        }
    }

    [Fact]
    public async Task QueryService_ShouldWork_AfterReload()
    {
        var path = CreateTempFilePath();
        try
        {
            var setupRepository = new InMemoryPlayerRepository(path);
            var player = new Player("Tester", 600000m);
            player.BuyVehicle(new IceVehicle("ICE-1", 100000m, 1600));
            player.BuyVehicle(new ElectricVehicle("EV-1", 180000m, 85));
            await setupRepository.SaveAsync(player);

            var loadRepository = new InMemoryPlayerRepository(path);
            await loadRepository.LoadAsync();
            var queryService = new GarageQueryService(loadRepository);

            var grouped = await queryService.GetVehicleCountByTypeAsync(player.Id);
            var statistics = await queryService.GetStatisticsAsync(player.Id);

            Assert.Equal(1, grouped["ICE"]);
            Assert.Equal(1, grouped["EV"]);
            Assert.Equal(2, statistics.VehiclesCount);
        }
        finally
        {
            DeleteTempFile(path);
        }
    }

    [Fact]
    public async Task FullFlow_LoadRaceUpgradeSell_ShouldPersistFinalState()
    {
        var path = CreateTempFilePath();
        try
        {
            var initialRepository = new InMemoryPlayerRepository(path);
            var player = new Player("Tester", 400000m);
            var vehicle = new IceVehicle("Megane", 90000m, 1800);
            player.BuyVehicle(vehicle);
            await initialRepository.SaveAsync(player);

            var flowRepository = new InMemoryPlayerRepository(path);
            await flowRepository.LoadAsync();
            var service = CreateGameEngine(flowRepository);

            var raceResult = await service.ParticipateInRaceAsync(player.Id, vehicle.Id);
            var upgradeResult = await service.UpgradeVehicleAsync(player.Id, vehicle.Id, "Chip", 12000m, 1.2m);
            var sellResult = await service.SellVehicleAsync(player.Id, vehicle.Id);

            Assert.True(raceResult.IsSuccess);
            Assert.True(upgradeResult.IsSuccess);
            Assert.True(sellResult.IsSuccess);

            var checkRepository = new InMemoryPlayerRepository(path);
            var loadedPlayers = await checkRepository.LoadAsync();
            var loadedPlayer = Assert.Single(loadedPlayers);
            Assert.Empty(loadedPlayer.Garage);
            Assert.Equal(1, loadedPlayer.RacesCompleted);
        }
        finally
        {
            DeleteTempFile(path);
        }
    }

    private static GameEngineService CreateGameEngine(IPlayerRepository repository)
    {
        var factory = new RaceRewardStrategyFactory(
            new ElectricRaceRewardStrategy(),
            new IceRaceRewardStrategy());

        return new GameEngineService(repository, factory);
    }

    private static string CreateTempFilePath()
    {
        var tempDirectory = Path.Combine(Path.GetTempPath(), "autodealer-tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDirectory);
        return Path.Combine(tempDirectory, "players.json");
    }

    private static void DeleteTempFile(string path)
    {
        var directory = Path.GetDirectoryName(path);
        if (directory != null && Directory.Exists(directory))
        {
            Directory.Delete(directory, true);
        }
    }
}
