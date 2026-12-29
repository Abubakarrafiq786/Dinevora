using DInevora.Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace DInevora.Services.Interface
{
    public interface IGeofenceService
    {
        double CalculateDistanceMeters(double lat1, double lon1, double lat2, double lon2);
        bool IsWithinRadius(double guestLat, double guestLon, Restaurant restaurant);
        bool IsWithinRadius(double guestLat, double guestLon,
            double restaurantLat, double restaurantLon, int radiusMeters);
    }
}
