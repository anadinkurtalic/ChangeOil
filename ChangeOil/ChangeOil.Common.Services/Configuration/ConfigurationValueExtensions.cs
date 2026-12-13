using Microsoft.Extensions.Configuration;

namespace ChangeOil.Common.Services.Configuration
{
    public static class ConfigurationValueExtensions
    {
        /// <summary>
        /// Returns a required configuration value or throws a clear error if it is missing from the .env file.
        /// </summary>
        public static string GetRequiredValue(this IConfiguration configuration, string key)
        {
            var value = configuration[key];
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new InvalidOperationException($"Nedostaje konfiguracijska vrijednost '{key}'. Provjeri .env fajl u korijenu repozitorija.");
            }

            return value;
        }
    }
}
