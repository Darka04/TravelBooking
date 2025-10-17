using TravelBookingDemo.Models;

namespace TravelBookingDemo.Strategies
{
    public class PlaneCostStrategy : BaseCostStrategy
    {
        public override string Name => "Самолёт";

        public override decimal Calculate(TravelRequest r)
        {
            // авиа: дорогая базовая ставка и сборы
            decimal basePerKm = 0.25m;
            decimal baseFee = 30m;

            decimal passengerKm = DiscountedPassengerKm(r);
            decimal subtotal = passengerKm * basePerKm + baseFee;

            subtotal *= ClassMultiplier(r.ServiceClass);
            subtotal *= RegionMultiplier(r.RegionCode);
            subtotal *= GroupDiscountMultiplier(r.Adults + r.Children + r.Seniors);

            subtotal += BaggageCost(r.Bags, r.Transport);
            subtotal += ExtrasCost(r.Meal, r.Wifi, r.Transport);
            return decimal.Round(subtotal, 2);
        }
    }
}