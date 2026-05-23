using AutoDealer.Domain;

namespace AutoDealer.Application;

public class GameEngineService
{
    private readonly IPlayerRepository _playerRepository;
    private readonly RaceRewardStrategyFactory _raceRewardStrategyFactory;

    private const decimal RaceEntryFee = 1000m;
    private const decimal SellCommissionRate = 0.07m;
    private const decimal SellMinBasePriceRate = 0.40m;
    private const decimal LoyaltyDiscountRate = 0.10m;

    public GameEngineService(
        IPlayerRepository playerRepository,
        RaceRewardStrategyFactory raceRewardStrategyFactory)
    {
        _playerRepository = playerRepository;
        _raceRewardStrategyFactory = raceRewardStrategyFactory;
    }

    public async Task LoadPlayersAsync(CancellationToken cancellationToken = default)
    {
        await _playerRepository.LoadAsync(cancellationToken);
    }

    public async Task<(bool IsSuccess, string Message)> TryUpgradeVehicleAsync(
        Guid playerId,
        Guid vehicleId,
        string partName,
        decimal cost,
        decimal multiplier,
        CancellationToken cancellationToken = default)
    {
        var player = await _playerRepository.GetByIdAsync(playerId, cancellationToken);
        if (player == null)
        {
            return (false, "Гравця не знайдено.");
        }

        try
        {
            var vehicle = player.Garage.FirstOrDefault(v => v.Id == vehicleId);
            if (vehicle == null)
            {
                return (false, "Автомобіль не знайдено в гаражі.");
            }

            if (multiplier >= 1.5m && vehicle.GetPerformanceScore() < 2.5)
            {
                return (false, "Преміум-деталі доступні лише для авто з продуктивністю від 2.5.");
            }

            var discount = player.RacesCompleted >= 3 ? LoyaltyDiscountRate : 0m;
            var part = new Part(partName, cost, multiplier);
            player.UpgradeVehicle(vehicleId, part, discount);
            await _playerRepository.SaveAsync(player, cancellationToken);

            var discountMessage = discount > 0 ? " (знижка лояльності 10%)" : string.Empty;
            return (true, $"Модифікацію успішно встановлено{discountMessage}. Поточний баланс гравця: {player.Balance:N2} грн.");
        }
        catch (Exception ex)
        {
            return (false, $"Помилка модифікації: {ex.Message}");
        }
    }

    public async Task<(bool IsSuccess, decimal PrizeEarned, string Message)> TryParticipateInRaceAsync(
        Guid playerId,
        Guid vehicleId,
        CancellationToken cancellationToken = default)
    {
        var player = await _playerRepository.GetByIdAsync(playerId, cancellationToken);
        if (player == null)
        {
            return (false, 0m, "Гравця не знайдено.");
        }

        var vehicle = player.Garage.FirstOrDefault(v => v.Id == vehicleId);
        if (vehicle == null)
        {
            return (false, 0m, "Автомобіль не знайдено в гаражі.");
        }

        try
        {
            player.SpendMoney(RaceEntryFee);
        }
        catch (Exception ex)
        {
            return (false, 0m, $"Неможливо оплатити внесок на заїзд ({RaceEntryFee:N2} грн): {ex.Message}");
        }

        var strategy = _raceRewardStrategyFactory.Resolve(vehicle);
        var prizeEarned = strategy.CalculatePrize(vehicle);

        player.EarnMoney(prizeEarned);
        player.RegisterRaceCompleted();
        await _playerRepository.SaveAsync(player, cancellationToken);

        return (true, prizeEarned, $"Заїзд завершено! Внесок: {RaceEntryFee:N2} грн. Поточний баланс: {player.Balance:N2} грн.");
    }

    public async Task<(bool IsSuccess, decimal Earned, string Message)> TrySellVehicleAsync(
        Guid playerId,
        Guid vehicleId,
        CancellationToken cancellationToken = default)
    {
        var player = await _playerRepository.GetByIdAsync(playerId, cancellationToken);
        if (player == null)
        {
            return (false, 0m, "Гравця не знайдено.");
        }

        var vehicle = player.Garage.FirstOrDefault(v => v.Id == vehicleId);
        if (vehicle == null)
        {
            return (false, 0m, "Автомобіль не знайдено в гаражі.");
        }

        var gross = vehicle.CalculateMarketValue();
        var net = decimal.Round(gross * (1 - SellCommissionRate), 2, MidpointRounding.AwayFromZero);
        var minimum = decimal.Round(vehicle.BasePrice * SellMinBasePriceRate, 2, MidpointRounding.AwayFromZero);
        var finalAmount = Math.Max(net, minimum);

        player.SellVehicle(vehicleId, finalAmount);
        await _playerRepository.SaveAsync(player, cancellationToken);

        return (true, finalAmount, $"Авто продано. Комісія: {SellCommissionRate:P0}. Виплата: {finalAmount:N2} грн.");
    }
}