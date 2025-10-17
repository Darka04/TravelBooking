using System;
using TravelBookingDemo.Models;
using TravelBookingDemo.Strategies;

namespace TravelBookingDemo.Context
{
    public class TravelBookingContext
    {
        private ICostCalculationStrategy? _strategy;

        public string? CurrentStrategyName => _strategy?.Name;

        public void SetStrategy(ICostCalculationStrategy strategy)
        {
            _strategy = strategy ?? throw new ArgumentNullException(nameof(strategy));
        }

        public decimal Calculate(TravelRequest request)
        {
            if (_strategy is null) throw new InvalidOperationException("Стратегия не установлена.");
            Validate(request);
            return _strategy.Calculate(request);
        }

        private static void Validate(TravelRequest r)
        {
            if (r.DistanceKm <= 0) throw new ArgumentOutOfRangeException(nameof(r.DistanceKm), "Расстояние должно быть > 0.");
            if (r.Adults + r.Children + r.Seniors <= 0) throw new ArgumentOutOfRangeException(nameof(r), "Нужен хотя бы 1 пассажир.");
            if (r.Bags < 0) throw new ArgumentOutOfRangeException(nameof(r.Bags), "Количество багажа не может быть отрицательным.");
        }
    }
}