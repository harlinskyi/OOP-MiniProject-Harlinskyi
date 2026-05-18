using AutoDealer.Domain;

namespace AutoDealer.Application;

public interface IPlayerRepository
{
    Player? GetById(Guid id);
    void Save(Player player);
}