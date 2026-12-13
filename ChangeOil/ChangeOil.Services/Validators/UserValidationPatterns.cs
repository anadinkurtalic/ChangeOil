namespace ChangeOil.Services.Validators
{
    internal static class UserValidationPatterns
    {
        // Allowed: an optional leading +, then digits, spaces, dashes and slashes (6-20 characters).
        public const string PhoneNumber = @"^\+?[0-9][0-9\s\-/]{5,19}$";

        public const string PhoneNumberMessage = "Unesite validan broj telefona, npr. +387 61 123 456 ili 061/123-456.";
    }
}
