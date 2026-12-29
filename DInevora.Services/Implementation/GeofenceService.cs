using DInevora.Entities.Entities;
using DInevora.Services.Interface;
using System;
using System.Collections.Generic;
using System.Text;

namespace DInevora.Services.Implementation
{
    public class GeofenceService : IGeofenceService
    {
        private const double EarthRadiusMeters = 6371000;

        public double CalculateDistanceMeters(double lat1, double lon1, double lat2, double lon2)
        {
            var dLat = ToRadians(lat2 - lat1);
            var dLon = ToRadians(lon2 - lon1);

            var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                    Math.Cos(ToRadians(lat1)) * Math.Cos(ToRadians(lat2)) *
                    Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

            var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            return EarthRadiusMeters * c;
        }

        public bool IsWithinRadius(double guestLat, double guestLon, Restaurant restaurant) =>
            IsWithinRadius(guestLat, guestLon,
                restaurant.Latitude, restaurant.Longitude, restaurant.RadiusMeters);

        public bool IsWithinRadius(double guestLat, double guestLon,
            double restaurantLat, double restaurantLon, int radiusMeters)
        {
            var distance = CalculateDistanceMeters(guestLat, guestLon, restaurantLat, restaurantLon);
            return distance <= radiusMeters;
        }

        private static double ToRadians(double degrees) => degrees * Math.PI / 180.0;
    }
}
