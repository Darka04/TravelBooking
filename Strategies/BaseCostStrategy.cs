using System;
using System.Collections.Generic;
using TravelBookingDemo.Models;

namespace TravelBookingDemo.Strategies
{
    public abstract class BaseCostStrategy : ICostCalculationStrategy
    {
        public abstract string Name { get; }

        // Базовые коэффициенты, доступные всем стратегиям
        protected virtual decimal ClassMultiplier(ServiceClass cl) => cl switch
        {
            ServiceClass.Business => 1.6m,
            _ => 1.0m
        };

        protected virtual decimal RegionMultiplier(string regionCode)
        {
            if (string.IsNullOrWhiteSpace(regionCode)) return 1.0m;
            return regionCode.ToUpperInvariant() switch
            {
                "EU" => 1.15m,
                "US" => 1.10m,
                "KZ" => 0.95m,
                _ => 1.0m
            };
        }

        protected virtual decimal ExtrasCost(bool meal, bool wifi, TransportType t)
        {
            decimal total = 0m;
            if (meal) total += 8m;
            if (wifi) total += t == TransportType.Bus ? 2m : 5m;
            return total;
        }

        protected virtual decimal BaggageCost(int bags, TransportType t)
        {
            if (bags <= 0) return 0m;
            return t switch
            {
                TransportType.Plane => bags * 12m,
                TransportType.Train => bags * 6m,
                TransportType.Bus => bags * 4m,
                _ => bags * 5m
            };
        }

        protected virtual decimal PerPassengerDiscount(bool isChild, bool isSenior)
        {
            if (isChild) return 0.5m;   // 50% скидка
            if (isSenior) return 0.7m;  // 30% скидка
            return 1.0m;                // без скидки
        }

        protected virtual decimal GroupDiscountMultiplier(int totalPassengers)
            => totalPassengers >= 5 ? 0.9m : 1.0m; // 10% скидка группам >=5

        // Общая вспомогательная функция для подсчёта «пассажиро-километров» с учётом скидок
        protected decimal DiscountedPassengerKm(TravelRequest r)
        {
            int total = r.Adults + r.Children + r.Seniors;
            if (total <= 0) throw new ArgumentOutOfRangeException(nameof(r), "Должен быть хотя бы 1 пассажир.");

            decimal adults = r.Adults * 1.0m;
            decimal children = r.Children * 0.5m;
            decimal seniors = r.Seniors * 0.7m;
            decimal sumMultipliers = adults + children + seniors;

            return sumMultipliers * r.DistanceKm;
        }

        public abstract decimal Calculate(TravelRequest request);
    }
}