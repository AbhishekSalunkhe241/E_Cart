
using System;
using System.Configuration;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

namespace ECart
{
    public class CashfreeService
    {
        private static readonly HttpClient client =
            new HttpClient();

        private static readonly string ApiUrl =
            "https://sandbox.cashfree.com/pg";

        private static readonly string ApiVersion =
            "2025-01-01";

        // Read Cashfree credentials
        private static void AddHeaders(HttpRequestMessage request)
        {
            string appId =
                ConfigurationManager.AppSettings["CashfreeAppId"];

            string secretKey =
                ConfigurationManager.AppSettings["CashfreeSecretKey"];

            string environment =
                ConfigurationManager.AppSettings["CashfreeEnvironment"];

            if (environment != "sandbox")
            {
                throw new Exception(
                    "Only Cashfree Sandbox is enabled.");
            }

            if (string.IsNullOrWhiteSpace(appId) ||
                string.IsNullOrWhiteSpace(secretKey))
            {
                throw new Exception(
                    "Cashfree credentials are missing in Web.config.");
            }

            request.Headers.Add("x-client-id", appId);
            request.Headers.Add("x-client-secret", secretKey);
            request.Headers.Add("x-api-version", ApiVersion);
            request.Headers.Accept.ParseAdd("application/json");
        }

        // Create Cashfree payment order
        public static async Task<JObject> CreateOrderAsync(
            string orderId,
            decimal amount,
            string customerId,
            string customerPhone,
            string customerEmail,
            string returnUrl)
        {
            JObject requestData = new JObject
            {
                { "order_id", orderId },
                { "order_amount", amount },
                { "order_currency", "INR" },

                {
                    "customer_details", new JObject
                    {
                        { "customer_id", customerId },
                        { "customer_phone", customerPhone },
                        { "customer_email", customerEmail }
                    }
                },

                {
                    "order_meta", new JObject
                    {
                        { "return_url", returnUrl }
                    }
                }
            };

            using (HttpRequestMessage request =
                new HttpRequestMessage(
                    HttpMethod.Post, ApiUrl + "/orders"))
            {
                AddHeaders(request);

                request.Content = new StringContent(
                    requestData.ToString(),
                    Encoding.UTF8,
                    "application/json");

                HttpResponseMessage response =
                    await client.SendAsync(request);

                string responseText =
                    await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    throw new Exception(
                        "Cashfree API Error: " + responseText);
                }

                return JObject.Parse(responseText);
            }
        }

        // Fetch all payment attempts for a Cashfree order
        public static async Task<JArray> GetPaymentsAsync(
            string cashfreeOrderId)
        {
            if (string.IsNullOrWhiteSpace(cashfreeOrderId))
            {
                throw new Exception(
                    "Cashfree order ID is missing.");
            }

            string url = ApiUrl + "/orders/" +
                Uri.EscapeDataString(cashfreeOrderId) +
                "/payments";

            using (HttpRequestMessage request =
                new HttpRequestMessage(HttpMethod.Get, url))
            {
                AddHeaders(request);

                HttpResponseMessage response =
                    await client.SendAsync(request);

                string responseText =
                    await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    throw new Exception(
                        "Cashfree Payment Verification Error: " +
                        responseText);
                }

                return JArray.Parse(responseText);
            }
        }

        // Check whether any payment attempt succeeded
        public static async Task<bool> IsPaymentSuccessfulAsync(
            string cashfreeOrderId)
        {
            JArray payments =
                await GetPaymentsAsync(cashfreeOrderId);

            foreach (JToken payment in payments)
            {
                string status =
                    Convert.ToString(payment["payment_status"]);

                if (string.Equals(
                    status,
                    "SUCCESS",
                    StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
