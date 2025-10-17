using System;
using System.Globalization;
using TravelBookingDemo.Context;
using TravelBookingDemo.Models;
using TravelBookingDemo.Strategies;

namespace TravelBookingDemo
{
    class Program
    {
        static void Main(string[] args)
        {
            CultureInfo.CurrentCulture = new CultureInfo("kk-KZ");
            CultureInfo.CurrentUICulture = new CultureInfo("kk-KZ");

            Console.WriteLine("=== Travel Book ===");
            var ctx = new TravelBookingContext();

            Console.WriteLine("Выберите транспорт: 1) Самолёт  2) Поезд  3) Автобус");
            Console.Write("Ваш выбор: ");
            var t = Console.ReadLine();
            switch (t)
            {
                case "1": ctx.SetStrategy(new PlaneCostStrategy()); break;
                case "2": ctx.SetStrategy(new TrainCostStrategy()); break;
                case "3": ctx.SetStrategy(new BusCostStrategy()); break;
                default: Console.WriteLine("Неверный выбор."); return;
            }

            var distance = ReadDecimal("Введите расстояние (км): ");
            Console.WriteLine("Класс обслуживания: 1) Эконом  2) Бизнес");
            var cls = Console.ReadLine();
            var service = cls == "2" ? ServiceClass.Business : ServiceClass.Economy;

            var adults = ReadInt("Взрослые: ");
            var children = ReadInt("Дети: ");
            var seniors = ReadInt("Пенсионеры: ");
            var bags = ReadInt("Количество мест багажа: ");
            var region = "KZ";

            var meal = ReadYesNo("Питание (+8 у.е.)? (y/n): ");
            var wifi = ReadYesNo("WiFi (+2..5 у.е.)? (y/n): ");

            var transport = (TransportType)int.Parse(t!);
            var req = new TravelRequest(transport, distance, service, adults, children, seniors, bags, region, meal, wifi);

            try
            {
                var cost = ctx.Calculate(req);
                Console.WriteLine($"Стратегия: {ctx.CurrentStrategyName}"); 
                Console.WriteLine($"Итоговая стоимость: {cost:C}");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка: " + ex.Message);
            }

            // Демонстрация смены стратегии "на лету"
            Console.WriteLine("\nСменить стратегию на Поезд и посчитать заново? (y/n): ");
            if (ReadYesNo(null))
            {
                ctx.SetStrategy(new TrainCostStrategy());
                Console.WriteLine($"Стратегия: {ctx.CurrentStrategyName}");
                Console.WriteLine($"Новая стоимость: {ctx.Calculate(req):C}");
            }
        }

        static decimal ReadDecimal(string prompt)
        {
            while (true)
            {
                if (!string.IsNullOrEmpty(prompt)) Console.Write(prompt);
                var s = Console.ReadLine();
                if (decimal.TryParse(s, NumberStyles.Number, CultureInfo.InvariantCulture, out var v) && v > 0) return v;
                Console.WriteLine("Введите положительное число.");
            }
        }

        static int ReadInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                var s = Console.ReadLine();
                if (int.TryParse(s, out var v) && v >= 0) return v;
                Console.WriteLine("Введите неотрицательное целое.");
            }
        }

        static bool ReadYesNo(string? prompt)
        {
            while (true)
            {
                if (!string.IsNullOrEmpty(prompt)) Console.Write(prompt);
                var s = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();
                if (s == "y" || s == "д" || s == "да") return true;
                if (s == "n" || s == "н" || s == "нет") return false;
                Console.WriteLine("Введите y/n.");
            }
        }
    }
}