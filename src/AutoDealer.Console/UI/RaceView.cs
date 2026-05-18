// Файл: src/AutoDealer.Console/UI/RaceView.cs
using System;
using System.Collections.Generic;
using System.Linq;
using AutoDealer.Domain;

namespace AutoDealer.ConsoleApp.UI
{
    public static class RaceView
    {
        public static Vehicle? SelectVehicleForRacePrompt(List<Vehicle> vehicles)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("=== НЕЛЕГАЛЬНІ ВУЛИЧНІ ПЕРЕГОНИ (EARN MONEY) ===");
            Console.ResetColor();

            Console.WriteLine("Оберіть автомобіль, на якому вийдете на старт:");
            for (int i = 0; i < vehicles.Count; i++)
            {
                Console.WriteLine($" [{i + 1}] {vehicles[i].Model} (Потужність: {vehicles[i].GetPerformanceScore():F1} pts)");
            }
            Console.Write("\nВведіть номер автомобіля: ");

            if (!int.TryParse(Console.ReadLine(), out int index) || index < 1 || index > vehicles.Count)
            {
                return null;
            }

            return vehicles[index - 1];
        }
    }
}