using AutoDealer.Domain;

namespace AutoDealer.Application;

/// <summary>
/// Абстракція persistence для роботи з гравцями.
/// </summary>
public interface IPlayerRepository
{
    /// <summary>
    /// Повертає гравця за ідентифікатором.
    /// </summary>
    Task<Player?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Повертає всі наявні профілі гравців.
    /// </summary>
    Task<IReadOnlyCollection<Player>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Зберігає або оновлює стан гравця.
    /// </summary>
    Task SaveAsync(Player player, CancellationToken cancellationToken = default);

    /// <summary>
    /// Завантажує стан гравців зі сховища.
    /// </summary>
    Task<IReadOnlyCollection<Player>> LoadAsync(CancellationToken cancellationToken = default);
}