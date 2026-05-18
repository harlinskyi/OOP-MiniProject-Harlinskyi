using System;
using AutoDealer.Application;
using AutoDealer.Infrastructure.Persistence;
using AutoDealer.ConsoleApp.UI;

namespace AutoDealer.ConsoleApp
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            IPlayerRepository playerRepository = new InMemoryPlayerRepository();
            var gameService = new GameEngineService(playerRepository);

            Guid currentPlayerId = InMemoryDataSeeder.SeedDemoData(playerRepository);

            bool keepRunning = true;
            while (keepRunning)
            {
                var player = playerRepository.GetById(currentPlayerId);
                if (player == null)
                {
                    ConsoleRenderer.ShowError("Профіль гравця не знайдено в системі.");
                    break;
                }

                ConsoleRenderer.RenderHeader(player);
                ConsoleRenderer.RenderMenuOptions();

                string menuChoice = Console.ReadLine() ?? "";

                // У файл src/AutoDealer.Console/Program.cs всередину switch (menuChoice)
                switch (menuChoice)
                {
                    case "1":
                        GarageView.Display(player);
                        break;

                    case "2":
                        UpgradeController.Execute(player, gameService);
                        break;

                    case "3":
                        // Виклик нашого нового контролера заробітку коштів
                        RaceController.Execute(player, gameService);
                        break;

                    case "4":
                        keepRunning = false;
                        ConsoleRenderer.ShowGoodbyeMessage();
                        break;

                    default:
                        ConsoleRenderer.ShowError("Некоректний вибір. Оберіть варіант від 1 до 4.");
                        break;
                }
            }
        }
    }
}