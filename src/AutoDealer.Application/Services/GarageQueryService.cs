using AutoDealer.Domain;

namespace AutoDealer.Application;

public class GarageQueryService
{
    private readonly IPlayerRepository _playerRepository;

    public GarageQueryService(IPlayerRepository playerRepository)
    {
        _playerRepository = playerRepository;
    }

    public async Task<IReadOnlyCollection<Vehicle>> GetVehiclesSortedByMarketValueAsync(Guid playerId, CancellationToken cancellationToken = default)
    {
        var player = await _playerRepository.GetByIdAsync(playerId, cancellationToken);
        return player == null
            ? Array.Empty<Vehicle>()
            : player.Garage.OrderByDescending(v => v.CalculateMarketValue()).ToList();
    }

    public async Task<IReadOnlyCollection<Vehicle>> GetVehiclesWithAtLeastPartsAsync(Guid playerId, int minParts, CancellationToken cancellationToken = default)
    {
        var player = await _playerRepository.GetByIdAsync(playerId, cancellationToken);
        return player == null
            ? Array.Empty<Vehicle>()
            : player.Garage.Where(v => v.InstalledParts.Count >= minParts).ToList();
    }

    public async Task<IReadOnlyCollection<Vehicle>> GetElectricVehiclesBySohAsync(Guid playerId, int minSoh, CancellationToken cancellationToken = default)
    {
        var player = await _playerRepository.GetByIdAsync(playerId, cancellationToken);
        return player == null
            ? Array.Empty<Vehicle>()
            : player.Garage
                .OfType<ElectricVehicle>()
                .Where(v => v.BatteryStateOfHealth >= minSoh)
                .OrderByDescending(v => v.BatteryStateOfHealth)
                .Cast<Vehicle>()
                .ToList();
    }

    public async Task<Dictionary<string, int>> GetVehicleCountByTypeAsync(Guid playerId, CancellationToken cancellationToken = default)
    {
        var player = await _playerRepository.GetByIdAsync(playerId, cancellationToken);
        return player == null
            ? new Dictionary<string, int>()
            : player.Garage
                .GroupBy(v => v is ElectricVehicle ? "EV" : "ICE")
                .ToDictionary(g => g.Key, g => g.Count());
    }

    public async Task<GarageStatistics> GetStatisticsAsync(Guid playerId, CancellationToken cancellationToken = default)
    {
        var player = await _playerRepository.GetByIdAsync(playerId, cancellationToken);
        if (player == null || !player.Garage.Any())
        {
            return new GarageStatistics(0, 0, 0m, 0m, 0m);
        }

        var marketValues = player.Garage.Select(v => v.CalculateMarketValue()).ToArray();
        var totalParts = player.Garage.Sum(v => v.InstalledParts.Count);

        return new GarageStatistics(
            player.Garage.Count,
            totalParts,
            marketValues.Average(),
            marketValues.Max(),
            marketValues.Min());
    }
}

public record GarageStatistics(
    int VehiclesCount,
    int TotalInstalledParts,
    decimal AverageMarketValue,
    decimal MaxMarketValue,
    decimal MinMarketValue);
