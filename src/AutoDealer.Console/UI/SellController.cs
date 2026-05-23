using AutoDealer.Application;
using AutoDealer.Domain;

namespace AutoDealer.ConsoleApp.UI;

public static class SellController
{
    public static async Task ExecuteAsync(Player player, GameEngineService service, CancellationToken cancellationToken = default)
    {
        var vehicles = player.Garage.ToList();
        if (!vehicles.Any())
        {
            ConsoleRenderer.ShowError("У вашому гаражі немає автомобілів для продажу.");
            return;
        }

        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("--- ПРОДАЖ АВТОМОБІЛЯ ---");
        Console.ResetColor();

        for (var i = 0; i < vehicles.Count; i++)
        {
            var v = vehicles[i];
            Console.WriteLine($"[{i + 1}] {v.Model} | Ринок: {v.CalculateMarketValue():N2} грн");
        }

        Console.Write("Введіть номер авто для продажу: ");
        if (!int.TryParse(Console.ReadLine(), out var selectedIndex) || selectedIndex < 1 || selectedIndex > vehicles.Count)
        {
            ConsoleRenderer.ShowError("Некоректний номер авто.");
            return;
        }

        var selectedVehicle = vehicles[selectedIndex - 1];
        var result = await service.TrySellVehicleAsync(player.Id, selectedVehicle.Id, cancellationToken);
        if (result.IsSuccess)
        {
            ConsoleRenderer.ShowSuccess(result.Message);
            Console.WriteLine($"Отримано: +{result.Earned:N2} грн");
        }
        else
        {
            ConsoleRenderer.ShowError(result.Message);
        }

        UpgradeView.WaitForNavigation();
    }
}
