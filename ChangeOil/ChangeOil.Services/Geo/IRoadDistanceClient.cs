namespace ChangeOil.Services.Geo
{
    public interface IRoadDistanceClient
    {
        /// <summary>
        /// Driving distance in km from <paramref name="origin"/> to every destination, in the same order; an item is null
        /// when no road leads there. Returns null when the routing service is not available.
        /// </summary>
        Task<double?[]?> GetKilometresAsync(GeoPoint origin, IReadOnlyList<GeoPoint> destinations);
    }
}
