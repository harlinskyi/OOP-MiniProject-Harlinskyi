using System.Diagnostics;
using System.Threading;
using AutoDealer.Application;
using AutoDealer.Domain;

namespace AutoDealer.Infrastructure.Persistence;

/// <summary>
/// Decorator над <see cref="IPlayerRepository"/>, що збирає метрики викликів.
/// </summary>
public sealed class RepositoryMetricsDecorator : IPlayerRepository
{
    private readonly IPlayerRepository _inner;

    private long _getByIdCalls;
    private long _getAllCalls;
    private long _saveCalls;
    private long _loadCalls;
    private long _totalElapsedTicks;

    public RepositoryMetricsDecorator(IPlayerRepository inner)
    {
        _inner = inner;
    }

    public async Task<Player?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        Interlocked.Increment(ref _getByIdCalls);
        return await TrackAsync(() => _inner.GetByIdAsync(id, cancellationToken));
    }

    public async Task<IReadOnlyCollection<Player>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        Interlocked.Increment(ref _getAllCalls);
        return await TrackAsync(() => _inner.GetAllAsync(cancellationToken));
    }

    public async Task SaveAsync(Player player, CancellationToken cancellationToken = default)
    {
        Interlocked.Increment(ref _saveCalls);
        await TrackAsync(async () =>
        {
            await _inner.SaveAsync(player, cancellationToken);
            return true;
        });
    }

    public async Task<IReadOnlyCollection<Player>> LoadAsync(CancellationToken cancellationToken = default)
    {
        Interlocked.Increment(ref _loadCalls);
        return await TrackAsync(() => _inner.LoadAsync(cancellationToken));
    }

    /// <summary>
    /// Поточний snapshot метрик декоратора.
    /// </summary>
    public RepositoryMetricsSnapshot GetSnapshot()
    {
        var totalCalls = _getByIdCalls + _getAllCalls + _saveCalls + _loadCalls;
        var elapsedMs = TimeSpan.FromTicks(_totalElapsedTicks).TotalMilliseconds;
        var avgMs = totalCalls == 0 ? 0 : elapsedMs / totalCalls;

        return new RepositoryMetricsSnapshot(
            _getByIdCalls,
            _getAllCalls,
            _saveCalls,
            _loadCalls,
            elapsedMs,
            avgMs);
    }

    private async Task<T> TrackAsync<T>(Func<Task<T>> action)
    {
        var sw = Stopwatch.StartNew();
        try
        {
            return await action();
        }
        finally
        {
            sw.Stop();
            Interlocked.Add(ref _totalElapsedTicks, sw.ElapsedTicks);
        }
    }
}

/// <summary>
/// Агрегований зріз метрик репозиторію.
/// </summary>
public sealed record RepositoryMetricsSnapshot(
    long GetByIdCalls,
    long GetAllCalls,
    long SaveCalls,
    long LoadCalls,
    double TotalElapsedMilliseconds,
    double AverageCallMilliseconds);