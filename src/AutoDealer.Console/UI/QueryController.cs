using AutoDealer.Application;
using AutoDealer.Domain;

namespace AutoDealer.ConsoleApp.UI;

public static class QueryController
{
    public static async Task ExecuteAsync(Player player, GarageQueryService queryService, CancellationToken cancellationToken = default)
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("--- LINQ ЗАПИТИ ТА СТАТИСТИКА ГАРАЖА ---");
        Console.ResetColor();

        Console.WriteLine("[1] Авто за ринковою вартістю (спадання)");
        Console.WriteLine("[2] Авто з мінімум 1 встановленою деталлю");
        Console.WriteLine("[3] EV з SOH >= 80");
        Console.WriteLine("[4] Кількість авто по типах");
        Console.WriteLine("[5] Агрегована статистика");
        Console.Write("Оберіть запит (1-5): ");

        var choice = Console.ReadLine() ?? string.Empty;

        switch (choice)
        {
            case "1":
                var byValue = await queryService.GetVehiclesSortedByMarketValueAsync(player.Id, cancellationToken);
                foreach (var vehicle in byValue)
                {
                    Console.WriteLine($"- {vehicle.Model}: {vehicle.CalculateMarketValue():N2} грн");
                }
                break;

            case "2":
                var withParts = await queryService.GetVehiclesWithAtLeastPartsAsync(player.Id, 1, cancellationToken);
                foreach (var vehicle in withParts)
                {
                    Console.WriteLine($"- {vehicle.Model}: деталей {vehicle.InstalledParts.Count}");
                }
                break;

            case "3":
                var evs = await queryService.GetElectricVehiclesBySohAsync(player.Id, 80, cancellationToken);
                foreach (var vehicle in evs.OfType<ElectricVehicle>())
                {
                    Console.WriteLine($"- {vehicle.Model}: SOH {vehicle.BatteryStateOfHealth}%");
                }
                break;

            case "4":
                var byType = await queryService.GetVehicleCountByTypeAsync(player.Id, cancellationToken);
                foreach (var kvp in byType)
                {
                    Console.WriteLine($"- {kvp.Key}: {kvp.Value}");
                }
                break;

            case "5":
                var stats = await queryService.GetStatisticsAsync(player.Id, cancellationToken);
                Console.WriteLine($"К-сть авто: {stats.VehiclesCount}");
                Console.WriteLine($"К-сть встановлених деталей: {stats.TotalInstalledParts}");
                Console.WriteLine($"Середня ринкова вартість: {stats.AverageMarketValue:N2} грн");
                Console.WriteLine($"Макс. ринкова вартість: {stats.MaxMarketValue:N2} грн");
                Console.WriteLine($"Мін. ринкова вартість: {stats.MinMarketValue:N2} грн");
                break;

            default:
                ConsoleRenderer.ShowError("Некоректний вибір запиту.");
                return;
        }

        UpgradeView.WaitForNavigation();
    }
}
