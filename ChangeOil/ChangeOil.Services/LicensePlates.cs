namespace ChangeOil.Services
{
    public static class LicensePlates
    {
        /// <summary>"a12 - b  345" becomes "A12-B-345" so the same plate cannot be saved twice in different forms.</summary>
        public static string Normalize(string plate)
        {
            var parts = plate.Trim().ToUpperInvariant()
                .Split(new[] { ' ', '-' }, StringSplitOptions.RemoveEmptyEntries);
            return string.Join("-", parts);
        }
    }
}
