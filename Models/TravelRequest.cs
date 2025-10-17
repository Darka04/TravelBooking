using System.Collections.Generic;

namespace TravelBookingDemo.Models
{
    public record TravelRequest(
        TransportType Transport,
        decimal DistanceKm,
        ServiceClass ServiceClass,
        int Adults,
        int Children,
        int Seniors,
        int Bags,
        string RegionCode,
        bool Meal,
        bool Wifi
    );
}