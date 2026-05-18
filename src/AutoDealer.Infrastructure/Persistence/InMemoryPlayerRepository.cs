using AutoDealer.Application;
using AutoDealer.Domain;

namespace AutoDealer.Infrastructure.Persistence
{
    public class InMemoryPlayerRepository : IPlayerRepository
    {
        private readonly Dictionary<Guid, Player> _storage = new();

        public Player? GetById(Guid id) => _storage.TryGetValue(id, out var player) ? player : null;

        public void Save(Player player)
        {
            _storage[player.Id] = player;
        }
    }
}