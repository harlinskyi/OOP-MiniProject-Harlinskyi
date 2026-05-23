using System;
using AutoDealer.Application;
using AutoDealer.Infrastructure.Persistence;
using AutoDealer.ConsoleApp.UI;

namespace AutoDealer.ConsoleApp
{
    internal class Program
    {
        private static async Task Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            IPlayerRepository playerRepository = new InMemoryPlayerRepository();
            var raceStrategyFactory = new RaceRewardStrategyFactory(
                new ElectricRaceRewardStrategy(),
                new IceRaceRewardStrategy());

            var gameService = new GameEngineService(playerRepository, raceStrategyFactory);
            var queryService = new GarageQueryService(playerRepository);

            var loadedPlayers = await playerRepository.LoadAsync();
            Guid currentPlayerId;
            if (!loadedPlayers.Any())
            {
                currentPlayerId = await InMemoryDataSeeder.SeedDemoDataAsync(playerRepository);
            }
            else
            {
                currentPlayerId = loadedPlayers.First().Id;
            }


            bool keepRunning = true;
            while (keepRunning)
            {
                var player = await playerRepository.GetByIdAsync(currentPlayerId);
                if (player == null)
                {
                    ConsoleRenderer.ShowError("Профіль гравця не знайдено в системі.");
                    break;
                }

                ConsoleRenderer.RenderHeader(player);
                ConsoleRenderer.RenderMenuOptions();

                string menuChoice = Console.ReadLine() ?? "";

                switch (menuChoice)
                {
                    case "1":
                        GarageView.Display(player);
                        break;

                    case "2":
                        await UpgradeController.ExecuteAsync(player, gameService);
                        break;

                    case "3":
                        await RaceController.ExecuteAsync(player, gameService);
                        break;

                    case "4":
                        await QueryController.ExecuteAsync(player, queryService);
                        break;

                    case "5":
                        await SellController.ExecuteAsync(player, gameService);
                        break;

                    case "6":
                        keepRunning = false;
                        ConsoleRenderer.ShowGoodbyeMessage();
                        break;

                    default:
                        ConsoleRenderer.ShowError("Некоректний вибір. Оберіть варіант від 1 до 6.");
                        break;
                }
            }
        }
    }
}