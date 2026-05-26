using System.Collections.Concurrent;

namespace AutoDealer.Application;

/// <summary>
/// In-memory спостерігач для накопичення аналітики перегонів.
/// </summary>
public sealed class InMemoryRaceAnalyticsObserver : IRaceEventObserver
{
    private readonly ConcurrentQueue<RaceCompletedEvent> _events = new();

    /// <summary>
    /// Загальна кількість зафіксованих подій.
    /// </summary>
    public int TotalRaces => _events.Count;

    /// <summary>
    /// Сумарно зароблений призовий фонд.
    /// </summary>
    public decimal TotalPrize => _events.Sum(e => e.PrizeEarned);

    /// <summary>
    /// Останні N подій перегонів.
    /// </summary>
    public IReadOnlyCollection<RaceCompletedEvent> GetLatest(int count)
    {
        if (count <= 0)
        {
            return Array.Empty<RaceCompletedEvent>();
        }

        return _events.Reverse().Take(count).Reverse().ToArray();
    }

    public Task OnRaceCompletedAsync(RaceCompletedEvent raceEvent, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        _events.Enqueue(raceEvent);
        return Task.CompletedTask;
    }
}