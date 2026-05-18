using System;
using System.Linq;
using AutoDealer.Domain;

namespace AutoDealer.ConsoleApp.UI
{
    public static class GarageView
    {
        public static void Display(Player player)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"--- ГАРАЖ КОРИСТУВАЧА {player.Name.ToUpper()} ---");
            Console.ResetColor();

            if (!player.Garage.Any())
            {
                Console.WriteLine("Ваш гараж порожній.");
                return;
            }

            int index = 1;
            foreach (var vehicle in player.Garage)
            {
                decimal marketValue = vehicle.CalculateMarketValue();
                string typeInfo = vehicle is ElectricVehicle ev
                    ? $"[EV] SOH: {ev.BatteryStateOfHealth}%"
                    : $"[ДВЗ] Об'єм: {((IceVehicle)vehicle).EngineVolumeCc} куб.см";

                Console.ForegroundColor = ConsoleColor.White;
                Console.Write($" [{index}] ");
                Console.ForegroundColor = ConsoleColor.Magenta;
                Console.Write($"{vehicle.Model,-25}");
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.Write($" {typeInfo,-20}");
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($" Оціночна вартість: {marketValue:N2} грн");

                if (vehicle.InstalledParts.Any())
                {
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.WriteLine($"     └─ Встановлені деталі: {string.Join(", ", vehicle.InstalledParts.Select(p => p.Name))}");
                }
                index++;
            }

            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine("\nНатисніть будь-яку клавішу, щоб повернутися до меню...");
            Console.ResetColor();
            Console.ReadKey();
        }
    }
}