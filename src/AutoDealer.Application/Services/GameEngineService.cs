using AutoDealer.Domain;

namespace AutoDealer.Application;

public class GameEngineService
{
    private readonly IPlayerRepository _playerRepository;

    public GameEngineService(IPlayerRepository playerRepository) // DI [cite: 14]
    {
        _playerRepository = playerRepository;
    }

    public bool TryUpgradeVehicle(Guid playerId, Guid vehicleId, string partName, decimal cost, decimal multiplier, out string message)
    {
        var player = _playerRepository.GetById(playerId);
        if (player == null)
        {
            message = "Гравця не знайдено.";
            return false;
        }

        try
        {
            var part = new Part(partName, cost, multiplier);
            player.UpgradeVehicle(vehicleId, part);
            _playerRepository.Save(player);

            message = $"Модифікацію успішно встановлено! Поточний баланс гравця: {player.Balance} грн.";
            return true;
        }
        catch (Exception ex)
        {
            message = $"Помилка модифікації: {ex.Message}";
            return false;
        }
    }

    public bool TryParticipateInRace(Guid playerId, Guid vehicleId, out decimal prizeEarned, out string message)
    {
        prizeEarned = 0;
        var player = _playerRepository.GetById(playerId);
        if (player == null)
        {
            message = "Гравця не знайдено.";
            return false;
        }

        var vehicle = player.Garage.FirstOrDefault(v => v.Id == vehicleId);
        if (vehicle == null)
        {
            message = "Автомобіль не знайдено в гаражі.";
            return false;
        }

        double score = vehicle.GetPerformanceScore();

        var random = new Random();
        decimal basePrize = 20000m;
        decimal multiplier = (decimal)(random.NextDouble() * (1.5 - 0.5) + 0.5);

        prizeEarned = Math.Round(basePrize * (decimal)score * multiplier, 2);

        // Зараховуємо кошти гравцю
        player.EarnMoney(prizeEarned);
        _playerRepository.Save(player);

        message = $"Заїзд завершено! Завдяки потужності {vehicle.Model} ви посіли призове місце.";
        return true;
    }
}