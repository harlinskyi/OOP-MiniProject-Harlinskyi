using AutoDealer.Application;
using AutoDealer.Domain;

namespace AutoDealer.Infrastructure.Persistence
{
    public static class InMemoryDataSeeder
    {
        public static Guid SeedDemoData(IPlayerRepository repo)
        {
            var player = new Player("Кирило Русланович", 600000m);
            var megane = new IceVehicle("Renault Megane 3", 260000m, engineVolumeCc: 1598);
            var leaf = new ElectricVehicle("Nissan Leaf (24kWh)", 320000m, batterySoh: 82);

            player.BuyVehicle(megane);
            player.BuyVehicle(leaf);

            repo.Save(player);
            return player.Id;
        }
    }
}