using TravelBookingDemo.Models;

namespace TravelBookingDemo.Strategies
{
    public class BusCostStrategy : BaseCostStrategy
    {
        public override string Name => "Автобус";

        public override decimal Calculate(TravelRequest r)
        {
            decimal basePerKm = 0.07m;
            decimal baseFee = 4m;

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