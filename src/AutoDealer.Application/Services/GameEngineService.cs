using AutoDealer.Domain;

namespace AutoDealer.Application;

/// <summary>
/// Оркеструє ключові бізнес-операції гри: тюнінг, перегони та продаж авто.
/// </summary>
public class GameEngineService
{
    private readonly IPlayerRepository _playerRepository;
    private readonly RaceRewardStrategyFactory _raceRewardStrategyFactory;
    private readonly IReadOnlyCollection<IRaceEventObserver> _raceObservers;

    private const decimal RaceEntryFee = 1000m;
    private const decimal SellCommissionRate = 0.07m;
    private const decimal SellMinBasePriceRate = 0.40m;
    private const decimal LoyaltyDiscountRate = 0.10m;

    public GameEngineService(
        IPlayerRepository playerRepository,
        RaceRewardStrategyFactory raceRewardStrategyFactory,
        IEnumerable<IRaceEventObserver>? raceObservers = null)
    {
        _playerRepository = playerRepository;
        _raceRewardStrategyFactory = raceRewardStrategyFactory;
        _raceObservers = raceObservers?.ToArray() ?? Array.Empty<IRaceEventObserver>();
    }

    /// <summary>
    /// Завантажує стан гравців із persistence.
    /// </summary>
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
        var result = await UpgradeVehicleAsync(playerId, vehicleId, partName, cost, multiplier, cancellationToken);
        return (result.IsSuccess, result.Message);
    }

    public async Task<OperationResult> UpgradeVehicleAsync(
        Guid playerId,
        Guid vehicleId,
        string partName,
        decimal cost,
        decimal multiplier,
        CancellationToken cancellationToken = default)
    {
        var contextResult = await TryGetPlayerAndVehicleAsync(playerId, vehicleId, cancellationToken);
        if (!contextResult.IsSuccess)
        {
            return OperationResult.Failure(contextResult.Message);
        }

        var (player, vehicle) = contextResult.Value;

        try
        {
            if (multiplier >= 1.5m && vehicle.GetPerformanceScore() < 2.5)
            {
                return OperationResult.Failure("Преміум-деталі доступні лише для авто з продуктивністю від 2.5.");
            }

            var discount = player.RacesCompleted >= 3 ? LoyaltyDiscountRate : 0m;
            var part = new Part(partName, cost, multiplier);
            player.UpgradeVehicle(vehicleId, part, discount);
            await _playerRepository.SaveAsync(player, cancellationToken);

            var discountMessage = discount > 0 ? " (знижка лояльності 10%)" : string.Empty;
            return OperationResult.Success($"Модифікацію успішно встановлено{discountMessage}. Поточний баланс гравця: {player.Balance:N2} грн.");
        }
        catch (Exception ex)
        {
            return OperationResult.Failure($"Помилка модифікації: {ex.Message}");
        }
    }

    public async Task<(bool IsSuccess, decimal PrizeEarned, string Message)> TryParticipateInRaceAsync(
        Guid playerId,
        Guid vehicleId,
        CancellationToken cancellationToken = default)
    {
        var result = await ParticipateInRaceAsync(playerId, vehicleId, cancellationToken);
        return (result.IsSuccess, result.Value, result.Message);
    }

    public async Task<OperationResult<decimal>> ParticipateInRaceAsync(
        Guid playerId,
        Guid vehicleId,
        CancellationToken cancellationToken = default)
    {
        var contextResult = await TryGetPlayerAndVehicleAsync(playerId, vehicleId, cancellationToken);
        if (!contextResult.IsSuccess)
        {
            return OperationResult<decimal>.Failure(contextResult.Message);
        }

        var (player, vehicle) = contextResult.Value;

        try
        {
            player.SpendMoney(RaceEntryFee);
        }
        catch (Exception ex)
        {
            return OperationResult<decimal>.Failure($"Неможливо оплатити внесок на заїзд ({RaceEntryFee:N2} грн): {ex.Message}");
        }

        var strategy = _raceRewardStrategyFactory.Resolve(vehicle);
        var prizeEarned = strategy.CalculatePrize(vehicle);

        player.EarnMoney(prizeEarned);
        player.RegisterRaceCompleted();
        await _playerRepository.SaveAsync(player, cancellationToken);
        await NotifyRaceCompletedAsync(player, vehicle, prizeEarned, cancellationToken);

        var message = $"Заїзд завершено! Внесок: {RaceEntryFee:N2} грн. Поточний баланс: {player.Balance:N2} грн.";
        return OperationResult<decimal>.Success(prizeEarned, message);
    }

    public async Task<(bool IsSuccess, decimal Earned, string Message)> TrySellVehicleAsync(
        Guid playerId,
        Guid vehicleId,
        CancellationToken cancellationToken = default)
    {
        var result = await SellVehicleAsync(playerId, vehicleId, cancellationToken);
        return (result.IsSuccess, result.Value, result.Message);
    }

    public async Task<OperationResult<decimal>> SellVehicleAsync(
        Guid playerId,
        Guid vehicleId,
        CancellationToken cancellationToken = default)
    {
        var contextResult = await TryGetPlayerAndVehicleAsync(playerId, vehicleId, cancellationToken);
        if (!contextResult.IsSuccess)
        {
            return OperationResult<decimal>.Failure(contextResult.Message);
        }

        var (player, vehicle) = contextResult.Value;

        var gross = vehicle.CalculateMarketValue();
        var net = decimal.Round(gross * (1 - SellCommissionRate), 2, MidpointRounding.AwayFromZero);
        var minimum = decimal.Round(vehicle.BasePrice * SellMinBasePriceRate, 2, MidpointRounding.AwayFromZero);
        var finalAmount = Math.Max(net, minimum);

        player.SellVehicle(vehicleId, finalAmount);
        await _playerRepository.SaveAsync(player, cancellationToken);

        return OperationResult<decimal>.Success(finalAmount, $"Авто продано. Комісія: {SellCommissionRate:P0}. Виплата: {finalAmount:N2} грн.");
    }

    private async Task<OperationResult<(Player Player, Vehicle Vehicle)>> TryGetPlayerAndVehicleAsync(
        Guid playerId,
        Guid vehicleId,
        CancellationToken cancellationToken)
    {
        var player = await _playerRepository.GetByIdAsync(playerId, cancellationToken);
        if (player == null)
        {
            return OperationResult<(Player Player, Vehicle Vehicle)>.Failure("Гравця не знайдено.");
        }

        var vehicle = player.Garage.FirstOrDefault(v => v.Id == vehicleId);
        if (vehicle == null)
        {
            return OperationResult<(Player Player, Vehicle Vehicle)>.Failure("Автомобіль не знайдено в гаражі.");
        }

        return OperationResult<(Player Player, Vehicle Vehicle)>.Success((player, vehicle), "OK");
    }

    private async Task NotifyRaceCompletedAsync(Player player, Vehicle vehicle, decimal prizeEarned, CancellationToken cancellationToken)
    {
        if (_raceObservers.Count == 0)
        {
            return;
        }

        var raceEvent = new RaceCompletedEvent(player, vehicle, prizeEarned, DateTime.UtcNow);
        foreach (var observer in _raceObservers)
        {
            try
            {
                await observer.OnRaceCompletedAsync(raceEvent, cancellationToken);
            }
            catch
            {
                // Відмова окремого спостерігача не повинна ламати бізнес-операцію.
            }
        }
    }
}