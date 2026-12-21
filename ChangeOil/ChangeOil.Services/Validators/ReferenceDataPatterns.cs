namespace ChangeOil.Services.Validators
{
    internal static class ReferenceDataPatterns
    {
        // Letters of any alphabet (including č, ć, š, đ, ž), spaces, dots, apostrophes and dashes; must start with a letter.
        public const string Name = @"^\p{L}[\p{L} .'-]*$";

        // Like Name, but digits and "&" are allowed too (e.g. Mercedes-Benz, Lynk & Co); must start with a letter or digit.
        public const string BrandName = @"^[\p{L}\p{N}][\p{L}\p{N} .'&-]*$";
    }
}
