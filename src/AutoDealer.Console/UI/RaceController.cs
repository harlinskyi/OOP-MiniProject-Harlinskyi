// Файл: src/AutoDealer.Console/UI/RaceController.cs
using System;
using System.Linq;
using AutoDealer.Application;
using AutoDealer.Domain;

namespace AutoDealer.ConsoleApp.UI
{
    public static class RaceController
    {
        public static async Task ExecuteAsync(Player player, GameEngineService service, CancellationToken cancellationToken = default)
        {
            var vehicles = player.Garage.ToList();
            if (!vehicles.Any())
            {
                ConsoleRenderer.ShowError("У вашому гаражі немає машин для участі у перегонах.");
                return;
            }

            var selectedVehicle = RaceView.SelectVehicleForRacePrompt(vehicles);
            if (selectedVehicle == null)
            {
                ConsoleRenderer.ShowError("Некоректний вибір автомобіля.");
                return;
            }

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("\n3... 2... 1... СТАРТ! 🏁");
            await Task.Delay(1000, cancellationToken);

            var result = await service.TryParticipateInRaceAsync(player.Id, selectedVehicle.Id, cancellationToken);
            if (result.IsSuccess)
            {
                ConsoleRenderer.ShowSuccess($"{result.Message}\nВи заробили: +{result.PrizeEarned:N2} грн!");
            }
            else
            {
                ConsoleRenderer.ShowError(result.Message);
            }

            UpgradeView.WaitForNavigation();
        }
    }
}