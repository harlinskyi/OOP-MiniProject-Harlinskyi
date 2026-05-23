using AutoDealer.Domain;

namespace AutoDealer.Application;

public interface IPlayerRepository
{
    Task<Player?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<Player>> GetAllAsync(CancellationToken cancellationToken = default);
    Task SaveAsync(Player player, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<Player>> LoadAsync(CancellationToken cancellationToken = default);
}