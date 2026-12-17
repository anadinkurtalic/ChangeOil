namespace ChangeOil.Services.Validators
{
    internal static class ReferenceDataPatterns
    {
        // Letters of any alphabet (including č, ć, š, đ, ž), spaces, dots, apostrophes and dashes; must start with a letter.
        public const string Name = @"^\p{L}[\p{L} .'-]*$";
    }
}
