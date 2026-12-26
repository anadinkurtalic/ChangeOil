using System.Globalization;
using System.Resources;

namespace ChangeOil.Services.Resources
{
    /// <summary>
    /// Messages the API returns to users (validation, business rules, success messages), in English (Messages.resx)
    /// and Bosnian (Messages.bs.resx). The language of the current request comes from the Accept-Language header
    /// (request localization in Program.cs). Each member name is the key in the .resx files.
    /// </summary>
    public static class Messages
    {
        private static readonly ResourceManager ResourceManager =
            new("ChangeOil.Services.Resources.Messages", typeof(Messages).Assembly);

        private static string Get(string key) => ResourceManager.GetString(key, CultureInfo.CurrentUICulture) ?? key;

        private static string Format(string key, params object[] args) =>
            string.Format(CultureInfo.CurrentUICulture, Get(key), args);

        /// <summary>{0} is required.</summary>
        public static string Required(object field) => Format(nameof(Required), field);

        /// <summary>{0} must be at least {1} characters long.</summary>
        public static string MinLength(object field, object length) => Format(nameof(MinLength), field, length);

        /// <summary>{0} can be at most {1} characters long.</summary>
        public static string MaxLength(object field, object length) => Format(nameof(MaxLength), field, length);

        /// <summary>{0} can only contain letters, spaces and dashes, e.g. {1}.</summary>
        public static string LettersOnly(object field, object example) => Format(nameof(LettersOnly), field, example);

        /// <summary>{0} can only contain letters, digits, spaces and dashes, e.g. {1}.</summary>
        public static string LettersAndDigits(object field, object example) => Format(nameof(LettersAndDigits), field, example);

        /// <summary>Enter a valid email address, e.g. name@domain.com.</summary>
        public static string InvalidEmail => Get(nameof(InvalidEmail));

        /// <summary>Enter a valid phone number, e.g. +387 61 123 456 or 061/123-456.</summary>
        public static string InvalidPhone => Get(nameof(InvalidPhone));

        /// <summary>Select a country.</summary>
        public static string SelectCountry => Get(nameof(SelectCountry));

        /// <summary>First name</summary>
        public static string FieldFirstName => Get(nameof(FieldFirstName));

        /// <summary>Last name</summary>
        public static string FieldLastName => Get(nameof(FieldLastName));

        /// <summary>Email</summary>
        public static string FieldEmail => Get(nameof(FieldEmail));

        /// <summary>Username</summary>
        public static string FieldUsername => Get(nameof(FieldUsername));

        /// <summary>Password</summary>
        public static string FieldPassword => Get(nameof(FieldPassword));

        /// <summary>City name</summary>
        public static string FieldCityName => Get(nameof(FieldCityName));

        /// <summary>Vehicle brand name</summary>
        public static string FieldVehicleBrandName => Get(nameof(FieldVehicleBrandName));

        /// <summary>Name (English)</summary>
        public static string FieldNameEn => Get(nameof(FieldNameEn));

        /// <summary>Name (Bosnian)</summary>
        public static string FieldNameBs => Get(nameof(FieldNameBs));

        /// <summary>The record with Id {0} was not found.</summary>
        public static string RecordNotFound(object id) => Format(nameof(RecordNotFound), id);

        /// <summary>User with Id {0} was not found.</summary>
        public static string UserNotFoundById(object id) => Format(nameof(UserNotFoundById), id);

        /// <summary>The selected country does not exist.</summary>
        public static string SelectedCountryNotFound => Get(nameof(SelectedCountryNotFound));

        /// <summary>City '{0}' already exists in the selected country.</summary>
        public static string CityAlreadyExists(object name) => Format(nameof(CityAlreadyExists), name);

        /// <summary>City '{0}' cannot be deleted because workshops are located in it.</summary>
        public static string CityInUse(object name) => Format(nameof(CityInUse), name);

        /// <summary>Country '{0}' already exists.</summary>
        public static string CountryAlreadyExists(object name) => Format(nameof(CountryAlreadyExists), name);

        /// <summary>Country '{0}' cannot be deleted because it still has cities. Delete or move those cities first.</summary>
        public static string CountryInUse(object name) => Format(nameof(CountryInUse), name);

        /// <summary>Vehicle brand '{0}' already exists.</summary>
        public static string VehicleBrandAlreadyExists(object name) => Format(nameof(VehicleBrandAlreadyExists), name);

        /// <summary>Fuel type '{0}' already exists.</summary>
        public static string FuelTypeAlreadyExists(object name) => Format(nameof(FuelTypeAlreadyExists), name);

        /// <summary>Service category '{0}' already exists.</summary>
        public static string ServiceCategoryAlreadyExists(object name) => Format(nameof(ServiceCategoryAlreadyExists), name);

        /// <summary>Tag '{0}' already exists.</summary>
        public static string TagAlreadyExists(object name) => Format(nameof(TagAlreadyExists), name);

        /// <summary>Tag '{0}' cannot be deleted because workshops use it.</summary>
        public static string TagInUse(object name) => Format(nameof(TagInUse), name);

        /// <summary>Email address '{0}' is already in use.</summary>
        public static string EmailInUse(object email) => Format(nameof(EmailInUse), email);

        /// <summary>Username '{0}' is already taken.</summary>
        public static string UsernameTaken(object username) => Format(nameof(UsernameTaken), username);

        /// <summary>The current password is incorrect.</summary>
        public static string CurrentPasswordIncorrect => Get(nameof(CurrentPasswordIncorrect));

        /// <summary>The password confirmation does not match the new password.</summary>
        public static string PasswordConfirmationMismatch => Get(nameof(PasswordConfirmationMismatch));

        /// <summary>The new password must be at least 6 characters long.</summary>
        public static string NewPasswordTooShort => Get(nameof(NewPasswordTooShort));

        /// <summary>Password changed successfully.</summary>
        public static string PasswordChanged => Get(nameof(PasswordChanged));

        /// <summary>Wrong username or password.</summary>
        public static string WrongCredentials => Get(nameof(WrongCredentials));

        /// <summary>The user account is deactivated.</summary>
        public static string AccountDeactivated => Get(nameof(AccountDeactivated));

        /// <summary>Refresh token is required.</summary>
        public static string RefreshTokenRequired => Get(nameof(RefreshTokenRequired));

        /// <summary>Session not found. Please sign in again.</summary>
        public static string SessionNotFound => Get(nameof(SessionNotFound));

        /// <summary>Your session has expired. Please sign in again.</summary>
        public static string SessionExpired => Get(nameof(SessionExpired));

        /// <summary>User not found.</summary>
        public static string UserNotFound => Get(nameof(UserNotFound));

        /// <summary>Registration was successful. You can now sign in.</summary>
        public static string RegistrationSuccessful => Get(nameof(RegistrationSuccessful));

        /// <summary>Welcome to ChangeOil</summary>
        public static string WelcomeEmailSubject => Get(nameof(WelcomeEmailSubject));

        /// <summary>Dear {0}, your account has been created successfully. You can now book appointments at workshops and follow the repair status of your vehicle.</summary>
        public static string WelcomeEmailBody(object firstName) => Format(nameof(WelcomeEmailBody), firstName);

        /// <summary>A server error occurred. Please try again later.</summary>
        public static string ServerError => Get(nameof(ServerError));

        /// <summary>The request could not be processed.</summary>
        public static string RequestNotProcessed => Get(nameof(RequestNotProcessed));
    }
}
