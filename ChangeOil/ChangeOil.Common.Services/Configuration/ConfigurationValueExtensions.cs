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
                throw new InvalidOperationException($"Missing configuration value '{key}'. Check the .env file in the repository root.");
            }

            return value;
        }
    }
}
