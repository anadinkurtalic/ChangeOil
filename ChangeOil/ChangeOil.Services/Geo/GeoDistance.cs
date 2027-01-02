namespace ChangeOil.Services.Geo
{
    /// <summary>
    /// Straight-line distance between two GPS positions along the Earth's surface (haversine formula). Used to order
    /// workshops and when the road distance is not available.
    /// </summary>
    public static class GeoDistance
    {
        private const double EarthRadiusKm = 6371;

        public static double Kilometres(double latitude1, double longitude1, double latitude2, double longitude2)
        {
            var dLat = ToRadians(latitude2 - latitude1);
            var dLon = ToRadians(longitude2 - longitude1);

            var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2)
                  + Math.Cos(ToRadians(latitude1)) * Math.Cos(ToRadians(latitude2)) * Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

            return EarthRadiusKm * 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
        }

        private static double ToRadians(double degrees) => degrees * Math.PI / 180;
    }
}
