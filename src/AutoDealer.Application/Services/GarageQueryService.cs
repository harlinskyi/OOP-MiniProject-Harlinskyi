using AutoDealer.Domain;

namespace AutoDealer.Application;

/// <summary>
/// Read-only запити та агрегати по гаражу гравця.
/// </summary>
public class GarageQueryService
{
    private readonly IPlayerRepository _playerRepository;

    public GarageQueryService(IPlayerRepository playerRepository)
    {
        _playerRepository = playerRepository;
    }

    /// <summary>
    /// Повертає авто, відсортовані за ринковою вартістю (від більшої до меншої).
    /// </summary>
    public async Task<IReadOnlyCollection<Vehicle>> GetVehiclesSortedByMarketValueAsync(Guid playerId, CancellationToken cancellationToken = default)
    {
        var player = await _playerRepository.GetByIdAsync(playerId, cancellationToken);
        return player == null
            ? Array.Empty<Vehicle>()
            : player.Garage.OrderByDescending(v => v.CalculateMarketValue()).ToList();
    }

    /// <summary>
    /// Повертає авто, у яких встановлено щонайменше <paramref name="minParts"/> деталей.
    /// </summary>
    public async Task<IReadOnlyCollection<Vehicle>> GetVehiclesWithAtLeastPartsAsync(Guid playerId, int minParts, CancellationToken cancellationToken = default)
    {
        var player = await _playerRepository.GetByIdAsync(playerId, cancellationToken);
        return player == null
            ? Array.Empty<Vehicle>()
            : player.Garage.Where(v => v.InstalledParts.Count >= minParts).ToList();
    }

    /// <summary>
    /// Повертає EV-авто з SOH не нижче заданого порогу.
    /// </summary>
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

    /// <summary>
    /// Повертає кількість авто у гаражі за типами EV/ICE.
    /// </summary>
    public async Task<Dictionary<string, int>> GetVehicleCountByTypeAsync(Guid playerId, CancellationToken cancellationToken = default)
    {
        var player = await _playerRepository.GetByIdAsync(playerId, cancellationToken);
        return player == null
            ? new Dictionary<string, int>()
            : player.Garage
                .GroupBy(v => v is ElectricVehicle ? "EV" : "ICE")
                .ToDictionary(g => g.Key, g => g.Count());
    }

    /// <summary>
    /// Повертає узагальнену статистику по гаражу.
    /// </summary>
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

    /// <summary>
    /// Розширення A: формує портфельний зріз гаража з інвестиційними метриками по кожному авто.
    /// </summary>
    public async Task<IReadOnlyCollection<VehiclePortfolioEntry>> GetPortfolioEntriesAsync(Guid playerId, CancellationToken cancellationToken = default)
    {
        var player = await _playerRepository.GetByIdAsync(playerId, cancellationToken);
        if (player == null)
        {
            return Array.Empty<VehiclePortfolioEntry>();
        }

        return player.Garage
            .Select(vehicle =>
            {
                var basePrice = vehicle.BasePrice;
                var marketValue = vehicle.CalculateMarketValue();
                var tuningValue = vehicle.CalculateTuningValue();
                var performance = vehicle.GetPerformanceScore();

                var roi = basePrice == 0m ? 0m : (marketValue - basePrice) / basePrice;
                var volatility = CalculateVolatilityScore(vehicle);
                var investmentPriority = decimal.Round((roi * 100m) + (decimal)performance - (volatility * 10m), 2, MidpointRounding.AwayFromZero);

                return new VehiclePortfolioEntry(
                    vehicle.Id,
                    vehicle.Model,
                    basePrice,
                    marketValue,
                    tuningValue,
                    performance,
                    volatility,
                    investmentPriority);
            })
            .OrderByDescending(x => x.InvestmentPriorityScore)
            .ToList();
    }

    /// <summary>
    /// Розширення B: визначає ТОП-кандидатів на апгрейд на основі портфельного зрізу.
    /// </summary>
    public async Task<IReadOnlyCollection<VehiclePortfolioEntry>> GetUpgradeCandidatesAsync(Guid playerId, int top = 3, CancellationToken cancellationToken = default)
    {
        if (top <= 0)
        {
            return Array.Empty<VehiclePortfolioEntry>();
        }

        var portfolio = await GetPortfolioEntriesAsync(playerId, cancellationToken);

        return portfolio
            .Where(x => x.PerformanceScore < 5.0d)
            .OrderByDescending(x => x.InvestmentPriorityScore)
            .ThenBy(x => x.VolatilityScore)
            .Take(top)
            .ToList();
    }

    /// <summary>
    /// Розширення C: будує план реінвестування бюджету гравця за кандидати на апгрейд.
    /// </summary>
    public async Task<ReinvestmentPlan> BuildReinvestmentPlanAsync(
        Guid playerId,
        decimal allocationRate = 0.25m,
        int top = 3,
        CancellationToken cancellationToken = default)
    {
        if (allocationRate is <= 0m or > 1m)
        {
            throw new ArgumentException("Коефіцієнт алокації має бути в межах (0;1].");
        }

        var player = await _playerRepository.GetByIdAsync(playerId, cancellationToken);
        if (player == null)
        {
            return new ReinvestmentPlan(0m, Array.Empty<ReinvestmentRecommendation>(), 0m);
        }

        var budget = decimal.Round(player.Balance * allocationRate, 2, MidpointRounding.AwayFromZero);
        if (budget <= 0m)
        {
            return new ReinvestmentPlan(0m, Array.Empty<ReinvestmentRecommendation>(), 0m);
        }

        var candidates = await GetUpgradeCandidatesAsync(playerId, top, cancellationToken);
        if (candidates.Count == 0)
        {
            return new ReinvestmentPlan(budget, Array.Empty<ReinvestmentRecommendation>(), budget);
        }

        var positivePrioritySum = candidates.Where(x => x.InvestmentPriorityScore > 0m).Sum(x => x.InvestmentPriorityScore);
        var useWeightedSplit = positivePrioritySum > 0m;

        var recommendations = new List<ReinvestmentRecommendation>(candidates.Count);
        decimal allocated = 0m;

        for (var i = 0; i < candidates.Count; i++)
        {
            var candidate = candidates.ElementAt(i);
            decimal portion;

            if (i == candidates.Count - 1)
            {
                portion = decimal.Round(budget - allocated, 2, MidpointRounding.AwayFromZero);
            }
            else if (useWeightedSplit)
            {
                portion = decimal.Round(budget * (candidate.InvestmentPriorityScore / positivePrioritySum), 2, MidpointRounding.AwayFromZero);
            }
            else
            {
                portion = decimal.Round(budget / candidates.Count, 2, MidpointRounding.AwayFromZero);
            }

            if (portion < 0m)
            {
                portion = 0m;
            }

            allocated += portion;

            recommendations.Add(new ReinvestmentRecommendation(
                candidate.VehicleId,
                candidate.Model,
                portion,
                BuildRecommendationReason(candidate)));
        }

        var unallocated = decimal.Round(budget - recommendations.Sum(x => x.RecommendedInvestment), 2, MidpointRounding.AwayFromZero);
        if (unallocated < 0m)
        {
            unallocated = 0m;
        }

        return new ReinvestmentPlan(budget, recommendations, unallocated);
    }

    private static decimal CalculateVolatilityScore(Vehicle vehicle)
    {
        var baseVolatility = vehicle is ElectricVehicle ? 0.35m : 0.25m;
        var partsVolatility = vehicle.InstalledParts.Count * 0.08m;
        return decimal.Round(baseVolatility + partsVolatility, 2, MidpointRounding.AwayFromZero);
    }

    private static string BuildRecommendationReason(VehiclePortfolioEntry candidate)
    {
        if (candidate.PerformanceScore < 3.5d)
        {
            return "Низька продуктивність: доцільний базовий performance-апгрейд.";
        }

        if (candidate.VolatilityScore > 0.7m)
        {
            return "Висока волатильність: рекомендовано помірну алокацію на стабілізаційні покращення.";
        }

        return "Збалансований кандидат: потенціал росту ринкової вартості при помірному ризику.";
    }
}

/// <summary>
/// Агрегована статистика гаражу.
/// </summary>
public record GarageStatistics(
    int VehiclesCount,
    int TotalInstalledParts,
    decimal AverageMarketValue,
    decimal MaxMarketValue,
    decimal MinMarketValue);

/// <summary>
/// Портфельний запис авто з інвестиційними метриками.
/// </summary>
public record VehiclePortfolioEntry(
    Guid VehicleId,
    string Model,
    decimal BasePrice,
    decimal MarketValue,
    decimal TuningValue,
    double PerformanceScore,
    decimal VolatilityScore,
    decimal InvestmentPriorityScore);

/// <summary>
/// Рекомендація щодо реінвестування в конкретне авто.
/// </summary>
public record ReinvestmentRecommendation(
    Guid VehicleId,
    string Model,
    decimal RecommendedInvestment,
    string Reason);

/// <summary>
/// План реінвестування по обраному бюджету.
/// </summary>
public record ReinvestmentPlan(
    decimal Budget,
    IReadOnlyCollection<ReinvestmentRecommendation> Recommendations,
    decimal UnallocatedBudget);
