using System.Globalization;

namespace ChangeOil.Services.Localization
{
    /// <summary>
    /// Picks the text for the language of the current request. The language comes from the Accept-Language
    /// header sent by the applications (request localization in Program.cs sets the current UI culture).
    /// </summary>
    public static class LocalizedText
    {
        public const string Bosnian = "bs";

        public static bool IsBosnian => CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == Bosnian;

        public static string Pick(string english, string bosnian) => IsBosnian ? bosnian : english;
    }
}
