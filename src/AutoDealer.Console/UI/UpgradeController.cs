using System;
using System.Linq;
using AutoDealer.Application;
using AutoDealer.Domain;

namespace AutoDealer.ConsoleApp.UI
{
    public static class UpgradeController
    {
        public static async Task ExecuteAsync(Player player, GameEngineService service, CancellationToken cancellationToken = default)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("--- МОДИФІКАЦІЯ ТА ТЮНІНГ АВТОМОБІЛЯ ---");
            Console.ResetColor();

            var vehicles = player.Garage.ToList();
            if (!vehicles.Any())
            {
                ConsoleRenderer.ShowError("У вашому гаражі немає автомобілів для тюнінгу.");
                return;
            }

            Console.WriteLine("Оберіть автомобіль із гаража для модернізації:");
            for (int i = 0; i < vehicles.Count; i++)
            {
                Console.WriteLine($" [{i + 1}] {vehicles[i].Model} (Поточна вартість: {vehicles[i].CalculateMarketValue():N2} грн)");
            }
            Console.Write("\nВведіть номер автомобіля: ");

            if (!int.TryParse(Console.ReadLine(), out int vehicleIndex) || vehicleIndex < 1 || vehicleIndex > vehicles.Count)
            {
                ConsoleRenderer.ShowError("Некоректний вибір номера автомобіля.");
                return;
            }
            var selectedVehicle = vehicles[vehicleIndex - 1];

            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"Обрано автомобіль: {selectedVehicle.Model}");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("ДОСТУПНІ НАБОРІ ДЕТАЛЕЙ У МАГАЗИНІ:");
            Console.ResetColor();

            var availableParts = new[]
            {
                new { Id = 1, Name = "Турбо-нагнітач Stage 2", Cost = 45000m, Multiplier = 1.4m },
                new { Id = 2, Name = "Спортивна підвіска", Cost = 25000m, Multiplier = 1.2m },
                new { Id = 3, Name = "Покращена прошивка ЕБУ (Чіп)", Cost = 15000m, Multiplier = 1.15m },
                new { Id = 4, Name = "Нова батарея (Збільшена ємність)", Cost = 120000m, Multiplier = 1.6m }
            };

            foreach (var item in availableParts)
            {
                Console.WriteLine($" [{item.Id}] {item.Name,-32} Ціна: {item.Cost,10:N2} грн | Множник: x{item.Multiplier}");
            }
            Console.Write("\nОберіть номер деталі для покупки: ");

            if (!int.TryParse(Console.ReadLine(), out int partIndex) || partIndex < 1 || partIndex > availableParts.Length)
            {
                ConsoleRenderer.ShowError("Некоректний вибір деталі з магазину.");
                return;
            }
            var selectedPart = availableParts[partIndex - 1];

            var result = await service.TryUpgradeVehicleAsync(
                player.Id,
                selectedVehicle.Id,
                selectedPart.Name,
                selectedPart.Cost,
                selectedPart.Multiplier,
                cancellationToken
            );

            if (result.IsSuccess)
            {
                ConsoleRenderer.ShowSuccess(result.Message);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"Нова ринкова ціна авто становить: {selectedVehicle.CalculateMarketValue():N2} грн!");
            }
            else
            {
                ConsoleRenderer.ShowError(result.Message);
            }

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("\nНатисніть будь-яку клавішу для повернення до головного меню...");
            Console.ResetColor();
            Console.ReadKey();
        }
    }
}