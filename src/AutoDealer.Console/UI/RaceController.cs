// Файл: src/AutoDealer.Console/UI/RaceController.cs
using System;
using System.Linq;
using AutoDealer.Application;
using AutoDealer.Domain;

namespace AutoDealer.ConsoleApp.UI
{
    public static class RaceController
    {
        public static void Execute(Player player, GameEngineService service)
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
            System.Threading.Thread.Sleep(1000); // Ефект очікування заїзду

            if (service.TryParticipateInRace(player.Id, selectedVehicle.Id, out decimal prize, out string msg))
            {
                ConsoleRenderer.ShowSuccess($"{msg}\nВи заробили: +{prize:N2} грн!");
            }
            else
            {
                ConsoleRenderer.ShowError(msg);
            }

            UpgradeView.WaitForNavigation();
        }
    }
}