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

            var raceObserver = new InMemoryRaceAnalyticsObserver();
            var metricsRepository = new RepositoryMetricsDecorator(new InMemoryPlayerRepository());
            IPlayerRepository playerRepository = metricsRepository;
            var raceStrategyFactory = new RaceRewardStrategyFactory(
                new ElectricRaceRewardStrategy(),
                new IceRaceRewardStrategy());

            var gameService = new GameEngineService(playerRepository, raceStrategyFactory, new[] { raceObserver });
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
                        PrintSessionSummary(metricsRepository, raceObserver);
                        break;

                    default:
                        ConsoleRenderer.ShowError("Некоректний вибір. Оберіть варіант від 1 до 6.");
                        break;
                }
            }
        }

        private static void PrintSessionSummary(
            RepositoryMetricsDecorator metricsRepository,
            InMemoryRaceAnalyticsObserver raceObserver)
        {
            var snapshot = metricsRepository.GetSnapshot();

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine();
            Console.WriteLine("--- Session Metrics ---");
            Console.WriteLine($"Repository calls: GetById={snapshot.GetByIdCalls}, GetAll={snapshot.GetAllCalls}, Save={snapshot.SaveCalls}, Load={snapshot.LoadCalls}");
            Console.WriteLine($"Repository timing: total={snapshot.TotalElapsedMilliseconds:N2} ms, avg={snapshot.AverageCallMilliseconds:N3} ms");
            Console.WriteLine($"Race analytics: total races={raceObserver.TotalRaces}, total prize={raceObserver.TotalPrize:N2} грн");
            Console.ResetColor();
        }
    }
}