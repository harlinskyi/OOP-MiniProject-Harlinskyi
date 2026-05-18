using System;
using System.Collections.Generic;
using System.Linq;
using AutoDealer.Domain;

namespace AutoDealer.ConsoleApp.UI
{
    public static class UpgradeView
    {
        /// <summary>
        /// Відображає інтерфейс вибору автомобіля з гаража гравця.
        /// </summary>
        public static Vehicle? SelectVehiclePrompt(List<Vehicle> vehicles)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("--- МОДИФІКАЦІЯ ТА ТЮНІНГ АВТОМОБІЛЯ ---");
            Console.ResetColor();

            Console.WriteLine("Оберіть автомобіль із гаража для модернізації:");
            for (int i = 0; i < vehicles.Count; i++)
            {
                Console.WriteLine($" [{i + 1}] {vehicles[i].Model} (Поточна вартість: {vehicles[i].CalculateMarketValue():N2} грн)");
            }
            Console.Write("\nВведіть номер автомобіля: ");

            if (!int.TryParse(Console.ReadLine(), out int vehicleIndex) || vehicleIndex < 1 || vehicleIndex > vehicles.Count)
            {
                return null;
            }

            return vehicles[vehicleIndex - 1];
        }

        /// <summary>
        /// Відображає доступні деталі в магазині та повертає обраний користувачем варіант.
        /// </summary>
        public static UpgradePartOption? SelectPartPrompt(Vehicle selectedVehicle, List<UpgradePartOption> availableParts)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"Обрано автомобіль: {selectedVehicle.Model}");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("ДОСТУПНІ НАБОРІ ДЕТАЛЕЙ У МАГАЗИНІ:");
            Console.ResetColor();

            foreach (var item in availableParts)
            {
                Console.WriteLine($" [{item.Id}] {item.Name,-32} Ціна: {item.Cost,10:N2} грн | Множник: x{item.Multiplier}");
            }
            Console.Write("\nОберіть номер деталі для покупки: ");

            if (!int.TryParse(Console.ReadLine(), out int partIndex) || partIndex < 1 || partIndex > availableParts.Count)
            {
                return null;
            }

            return availableParts[partIndex - 1];
        }

        /// <summary>
        /// Запитує підтвердження на повернення до меню.
        /// </summary>
        public static void WaitForNavigation()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("\nНатисніть будь-яку клавішу для повернення до головного меню...");
            Console.ResetColor();
            Console.ReadKey();
        }
    }

    /// <summary>
    /// Проста структура (DTO) для представлення варіантів деталей в інтерфейсі магазину.
    /// </summary>
    public class UpgradePartOption
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Cost { get; set; }
        public decimal Multiplier { get; set; }
    }
}