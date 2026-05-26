using System;
using AutoDealer.Domain;

namespace AutoDealer.ConsoleApp.UI
{
    public static class ConsoleRenderer
    {
        /// <summary>
        /// Відображає головну шапку застосунку з інформацією про поточний стан гравця.
        /// </summary>
        public static void RenderHeader(Player player)
        {
            if (player == null) return;

            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("==================================================");
            Console.WriteLine("      СИМУЛЯТОР АВТОДИЛЕРА \"AUTODEALER\" (ЛР 34)   ");
            Console.WriteLine("==================================================");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($" Клієнт: {player.Name,-20} Поточний баланс: {player.Balance:N2} грн");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("==================================================");
            Console.ResetColor();
            Console.WriteLine();
        }

        /// <summary>
        /// Виводить у консоль перелік доступних пунктів головного меню.
        /// </summary>
        public static void RenderMenuOptions()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(" ДОСТУПНІ ДІЇ:");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine(" [1] Переглянути гараж та оціночну вартість авто");
            Console.WriteLine(" [2] Модифікувати автомобіль (Встановити деталь)");
            Console.WriteLine(" [3] Взяти участь у перегонах (Заробити гроші)");
            Console.WriteLine(" [4] Гараж та статистика");
            Console.WriteLine(" [5] Продати автомобіль");
            Console.WriteLine(" [6] Вийти з гри");
            Console.WriteLine("--------------------------------------------------");
            Console.Write("Оберіть варіант (1-6): ");
            Console.ResetColor();
        }

        /// <summary>
        /// Відображає повідомлення про помилку у червоному кольорі та очікує натискання клавіші.
        /// </summary>
        public static void ShowError(string errorMsg)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n❌ ПОМИЛКА: {errorMsg}");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("Натисніть будь-яку клавішу для повернення до меню...");
            Console.ResetColor();
            Console.ReadKey();
        }

        /// <summary>
        /// Відображає повідомлення про успішне виконання операції.
        /// </summary>
        public static void ShowSuccess(string successMsg)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n🎉 УСПІХ: {successMsg}");
            Console.ResetColor();
        }

        /// <summary>
        /// Виводить прощальне повідомлення при закритті програми.
        /// </summary>
        public static void ShowGoodbyeMessage()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n==================================================");
            Console.WriteLine(" Дякуємо за гру! Вдалих угод на авторинку.");
            Console.WriteLine("==================================================");
            Console.ResetColor();
        }


    }
}