using Microsoft.Extensions.Configuration;

namespace ChangeOil.Services.Payments
{
    /// <summary>PayPal REST API settings from the .env file. While the client ID or secret is empty, PayPal payments are not offered.</summary>
    public class PayPalSettings
    {
        public string BaseUrl { get; init; } = string.Empty;
        public string ClientId { get; init; } = string.Empty;
        public string Secret { get; init; } = string.Empty;
        public string ReturnUrl { get; init; } = string.Empty;
        public string CancelUrl { get; init; } = string.Empty;

        public bool IsConfigured => !string.IsNullOrWhiteSpace(ClientId) && !string.IsNullOrWhiteSpace(Secret);

        public static PayPalSettings FromConfiguration(IConfiguration configuration)
        {
            return new PayPalSettings
            {
                BaseUrl = (configuration["PAYPAL_BASE_URL"] ?? string.Empty).TrimEnd('/'),
                ClientId = configuration["PAYPAL_CLIENT_ID"] ?? string.Empty,
                Secret = configuration["PAYPAL_SECRET"] ?? string.Empty,
                ReturnUrl = configuration["PAYPAL_RETURN_URL"] ?? string.Empty,
                CancelUrl = configuration["PAYPAL_CANCEL_URL"] ?? string.Empty
            };
        }
    }
}
