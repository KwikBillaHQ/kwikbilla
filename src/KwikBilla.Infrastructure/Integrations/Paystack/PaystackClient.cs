using KwikBilla.Application.Abstractions;
using KwikBilla.Application.Common.Models.Paystack;
using KwikBilla.Application.Common.Response;
using KwikBilla.Application.Settings;
using KwikBilla.Domain.Common;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace KwikBilla.Infrastructure.Integrations.Paystack
{
    internal class PaystackClient(IMemoryCache cache, 
        IOptions<AppSettings> options, 
        HttpClient http,
        ILogger<PaystackClient> logger) : IPaystackClient
    {
        private readonly PaystackSetting _settings = options.Value.Paystack;
        private readonly IMemoryCache _cache = cache;
        private readonly HttpClient _http = http;
        private readonly ILogger<PaystackClient> _logger = logger;
        private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

        /// <summary>
        /// Get list of banks
        /// </summary>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        /// <exception cref="ExternalServiceException"></exception>
        public async Task<ApiResponse<List<PaystackBank>>> GetBanksAsync(CancellationToken cancellationToken)
        {
            if (_cache.TryGetValue("paystack:banks", out List<PaystackBank>? banks))
                return ApiResponse.Ok(banks!);

            using var request = new HttpRequestMessage(HttpMethod.Get,$"{_settings.BaseUrl}/bank?country=nigeria&currency=NGN");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _settings.PrivateKey);

            using var response = await _http.SendAsync(request, cancellationToken);
            var content = await response.Content.ReadAsStringAsync(cancellationToken);

            var data = response.IsSuccessStatusCode
                ? JsonSerializer.Deserialize<PaystackBanksResponse>(content, JsonOptions)
                : null;

            if (data is not { Status: true })
            {
                _logger.LogError("Paystack bank list failed. Status: {Status}, Response: {Content}",
                    response.StatusCode, content);

                throw new ExternalServiceException("Could not load banks");
            }

            banks = data.Data?.Where(b => b.IsActive && !b.IsDeleted)
                .OrderBy(b => b.Name).ToList() ?? [];

            if (_settings.PrivateKey.StartsWith("sk_test_"))
                banks.Insert(0, new PaystackBank { Name = "Test Bank", Code = "001", IsActive = true, Type = "nuban", Currency = "NGN" });

            if (banks.Count > 0)
                _cache.Set("paystack:banks", banks, TimeSpan.FromHours(12));

            return ApiResponse.Ok(banks);
        }

        /// <summary>
        /// Resolves account details
        /// </summary>
        /// <param name="request"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        /// <exception cref="ExternalServiceException"></exception>
        public async Task<ApiResponse<PaystackAccountData>> ResolveAccountAsync(PaystackAccountQuery request, 
            CancellationToken token)
        {
            var url = $"{_settings.BaseUrl}/bank/resolve" + 
                $"?account_number={Uri.EscapeDataString(request.AccountNumber)}" + 
                $"&bank_code={Uri.EscapeDataString(request.BankCode)}";

            using var httpRequest = new HttpRequestMessage(HttpMethod.Get, url);
            httpRequest.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", _settings.PrivateKey);

            using var response = await _http.SendAsync(httpRequest, token);
            var content = await response.Content.ReadAsStringAsync(token);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError("Account resolution failed. Status: {Status}, Response: {Content}", 
                    response.StatusCode, content);

                throw new ExternalServiceException("Could not verify that account");
            }

            var data = JsonSerializer.Deserialize<PaystackAccountResponse>(content, JsonOptions);
            if (data is not { Status: true, Data: not null })
                throw new ExternalServiceException("Could not verify that account");

            return ApiResponse.Ok(new PaystackAccountData(
                data.Data.AccountNumber, 
                data.Data.AccountName, 
                request.BankCode));
        }

        /// <summary>
        /// Initializes new payment.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        /// <exception cref="ExternalServiceException"></exception>
        public async Task<ApiResponse<PaystackChargeResult>> ChargeAsync(PaystackChargeRequest request, 
            CancellationToken token)
        {
            if (string.IsNullOrWhiteSpace(request.SubAccountCode))
                throw new ConflictException("This merchant can't receive payments yet");

            using var httpRequest = new HttpRequestMessage(HttpMethod.Post, 
                $"{_settings.BaseUrl}/transaction/initialize");

            httpRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _settings.PrivateKey);
            httpRequest.Content = JsonContent.Create(new PaystackInitRequest
            {
                Email = request.Email,
                Amount = (long)Math.Round(request.Amount * 100),
                Reference = request.Reference,
                Callback_url = _settings.CallbackUrl,
                Subaccount = request.SubAccountCode
            }, options: JsonOptions);

            using var response = await _http.SendAsync(httpRequest, token);
            var content = await response.Content.ReadAsStringAsync(token);

            var data = response.IsSuccessStatusCode
                ? JsonSerializer.Deserialize<PaystackChargeResult>(content, JsonOptions)
                : null;

            if (data is not { Status: true })
            {
                _logger.LogError("Payment initialization failed. Reference: {Reference}, Status: {Status}, Response: {Content}",
                    request.Reference, response.StatusCode, content);

                throw new ExternalServiceException("Payment initialization failed.");
            }

            return ApiResponse.Ok(data);
        }

        /// <summary>
        /// Creates sub-accounts
        /// </summary>
        /// <param name="businessName"></param>
        /// <param name="bankCode"></param>
        /// <param name="accountNumber"></param>
        /// <param name="percentageCharge"></param>
        /// <param name="ct"></param>
        /// <returns></returns>
        /// <exception cref="ExternalServiceException"></exception>
        public async Task<ApiResponse<PaystackSubaccountData>> CreateSubaccountAsync(string businessName, 
            string bankCode, 
            string accountNumber, 
            CancellationToken ct)
         {
            using var request = new HttpRequestMessage(HttpMethod.Post, $"{_settings.BaseUrl}/subaccount");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _settings.PrivateKey);
            request.Content = JsonContent.Create(new PaystackSubaccountRequest(
                businessName, 
                bankCode, 
                accountNumber, 
                _settings.PercentageCharge));

            using var response = await _http.SendAsync(request, ct);
            var content = await response.Content.ReadAsStringAsync(ct);
            if (!response.IsSuccessStatusCode)
                throw new ExternalServiceException($"Subaccount failed: {content}");

            var result = JsonSerializer.Deserialize<PaystackSubaccountResponse>(content);
            if (result is not { Status: true, Data: not null })
                throw new ExternalServiceException($"Subaccount failed: {result?.Message}");

            return ApiResponse.Ok(result.Data);
        }
    }
}