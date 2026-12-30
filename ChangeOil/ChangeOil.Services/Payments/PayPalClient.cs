using ChangeOil.Model.Exceptions;
using ChangeOil.Services.Resources;
using Microsoft.Extensions.Logging;
using System.Globalization;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace ChangeOil.Services.Payments
{
    /// <summary>Calls the PayPal Orders API v2 (create an order, capture it after the client approved it).</summary>
    public class PayPalClient : IPayPalClient
    {
        private readonly HttpClient _httpClient;
        private readonly PayPalSettings _settings;
        private readonly ILogger<PayPalClient> _logger;

        public PayPalClient(HttpClient httpClient, PayPalSettings settings, ILogger<PayPalClient> logger)
        {
            _httpClient = httpClient;
            _settings = settings;
            _logger = logger;
        }

        public async Task<(string OrderId, string ApprovalUrl)> CreateOrderAsync(string referenceId, decimal amount, string currency)
        {
            var body = new
            {
                intent = "CAPTURE",
                purchase_units = new[]
                {
                    new
                    {
                        reference_id = referenceId,
                        amount = new { currency_code = currency, value = amount.ToString("0.00", CultureInfo.InvariantCulture) }
                    }
                },
                payment_source = new
                {
                    paypal = new
                    {
                        experience_context = new
                        {
                            brand_name = "ChangeOil",
                            user_action = "PAY_NOW",
                            shipping_preference = "NO_SHIPPING",
                            return_url = _settings.ReturnUrl,
                            cancel_url = _settings.CancelUrl
                        }
                    }
                }
            };

            using var document = await SendAsync(HttpMethod.Post, "/v2/checkout/orders", JsonSerializer.Serialize(body))
                ?? throw new ClientException(Messages.PayPalPaymentFailed);

            var root = document.RootElement;
            var approvalUrl = root.GetProperty("links").EnumerateArray()
                .Where(link => link.GetProperty("rel").GetString() is "payer-action" or "approve")
                .Select(link => link.GetProperty("href").GetString())
                .FirstOrDefault();

            if (approvalUrl == null)
            {
                throw new ClientException(Messages.PayPalPaymentFailed);
            }
            return (root.GetProperty("id").GetString()!, approvalUrl);
        }

        public async Task<PayPalCapture?> CaptureOrderAsync(string orderId)
        {
            using var document = await SendAsync(HttpMethod.Post, $"/v2/checkout/orders/{Uri.EscapeDataString(orderId)}/capture", "{}");
            if (document == null || document.RootElement.GetProperty("status").GetString() != "COMPLETED")
            {
                return null;
            }

            var unit = document.RootElement.GetProperty("purchase_units")[0];
            var capture = unit.GetProperty("payments").GetProperty("captures")[0];
            if (capture.GetProperty("status").GetString() != "COMPLETED")
            {
                return null;
            }

            var amount = capture.GetProperty("amount");
            return new PayPalCapture(
                unit.GetProperty("reference_id").GetString() ?? string.Empty,
                decimal.Parse(amount.GetProperty("value").GetString()!, CultureInfo.InvariantCulture),
                amount.GetProperty("currency_code").GetString() ?? string.Empty);
        }

        /// <summary>Sends a request with a new access token; returns null (and logs PayPal's answer) when PayPal refuses it.</summary>
        private async Task<JsonDocument?> SendAsync(HttpMethod method, string path, string json)
        {
            var request = new HttpRequestMessage(method, _settings.BaseUrl + path)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            };
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", await GetAccessTokenAsync());
            request.Headers.Add("Prefer", "return=representation");

            using var response = await _httpClient.SendAsync(request);
            var content = await response.Content.ReadAsStringAsync();
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("PayPal refused {Path}: {Status} {Content}", path, (int)response.StatusCode, content);
                return null;
            }
            return JsonDocument.Parse(content);
        }

        private async Task<string> GetAccessTokenAsync()
        {
            var request = new HttpRequestMessage(HttpMethod.Post, _settings.BaseUrl + "/v1/oauth2/token")
            {
                Content = new FormUrlEncodedContent(new Dictionary<string, string> { ["grant_type"] = "client_credentials" })
            };
            var credentials = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{_settings.ClientId}:{_settings.Secret}"));
            request.Headers.Authorization = new AuthenticationHeaderValue("Basic", credentials);

            using var response = await _httpClient.SendAsync(request);
            var content = await response.Content.ReadAsStringAsync();
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError("PayPal sign-in failed: {Status} {Content}. Check PAYPAL_CLIENT_ID and PAYPAL_SECRET in .env.", (int)response.StatusCode, content);
                throw new ClientException(Messages.PayPalNotConfigured);
            }

            using var document = JsonDocument.Parse(content);
            return document.RootElement.GetProperty("access_token").GetString()!;
        }
    }
}
