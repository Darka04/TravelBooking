using TravelBookingDemo.Models;

namespace TravelBookingDemo.Strategies
{
    public interface ICostCalculationStrategy
    {
        string Name { get; }
        decimal Calculate(TravelRequest request);
    }
}