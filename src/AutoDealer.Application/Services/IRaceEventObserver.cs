using AutoDealer.Domain;

namespace AutoDealer.Application;

/// <summary>
/// Спостерігач за подіями завершення перегонів.
/// </summary>
public interface IRaceEventObserver
{
    /// <summary>
    /// Викликається після успішного завершення перегонів.
    /// </summary>
    Task OnRaceCompletedAsync(RaceCompletedEvent raceEvent, CancellationToken cancellationToken = default);
}

/// <summary>
/// Подія завершення перегонів.
/// </summary>
/// <param name="Player">Гравець, що завершив заїзд.</param>
/// <param name="Vehicle">Автомобіль, що брав участь.</param>
/// <param name="PrizeEarned">Розмір призу.</param>
/// <param name="CompletedAtUtc">UTC-час завершення.</param>
public sealed record RaceCompletedEvent(
    Player Player,
    Vehicle Vehicle,
    decimal PrizeEarned,
    DateTime CompletedAtUtc);