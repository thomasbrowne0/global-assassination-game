namespace GlobalAssassination.Core.Helpers;

public static class GeoLocationHelper
{
    private const double EarthRadiusKm = 6371.0;

    /// <summary>
    /// Calculate the distance between two points on Earth using the Haversine formula
    /// </summary>
    /// <param name="lat1">Latitude of first point in degrees</param>
    /// <param name="lon1">Longitude of first point in degrees</param>
    /// <param name="lat2">Latitude of second point in degrees</param>
    /// <param name="lon2">Longitude of second point in degrees</param>
    /// <returns>Distance in meters</returns>
    public static double CalculateDistance(double lat1, double lon1, double lat2, double lon2)
    {
        var dLat = ToRadians(lat2 - lat1);
        var dLon = ToRadians(lon2 - lon1);

        var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                Math.Cos(ToRadians(lat1)) * Math.Cos(ToRadians(lat2)) *
                Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

        var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
        var distanceKm = EarthRadiusKm * c;

        return distanceKm * 1000; // Convert to meters
    }

    /// <summary>
    /// Check if two points are within a specified radius
    /// </summary>
    /// <param name="lat1">Latitude of first point</param>
    /// <param name="lon1">Longitude of first point</param>
    /// <param name="lat2">Latitude of second point</param>
    /// <param name="lon2">Longitude of second point</param>
    /// <param name="radiusMeters">Radius in meters</param>
    /// <returns>True if within radius, false otherwise</returns>
    public static bool IsWithinRadius(double lat1, double lon1, double lat2, double lon2, double radiusMeters)
    {
        var distance = CalculateDistance(lat1, lon1, lat2, lon2);
        return distance <= radiusMeters;
    }

    private static double ToRadians(double degrees)
    {
        return degrees * (Math.PI / 180);
    }
}
