using KwikBilla.Application.Settings;
using KwikBilla.Domain.Common;
using KwikBilla.Domain.Entities;
using KwikBilla.Infrastructure.Notifications.Email.Interfaces;
using KwikBilla.Infrastructure.Notifications.Email.Models.Resend;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Net.Http.Headers;
using System.Text;

namespace KwikBilla.Infrastructure.Notifications.Email
{
    internal class ResendClient(IOptions<AppSettings> options, ILogger<ResendClient> logger, HttpClient http) : IResendClient
    {
        private readonly ResendSetting _settings = options.Value.Resend;
        private readonly ILogger<ResendClient> _logger = logger;
        private readonly HttpClient _http = http;

        public async Task SendAsync(EmailMessage message, CancellationToken ct = default)
        {
            _logger.LogInformation($"SendAsync -> Sending email: {message.Id}");

            var emailBuilder = new ResendEmail($"{_settings.PlatformName} <{_settings.NoReply}>", message.To)
                .WithSubject(message.Subject)
                .WithHtml(message.Body);

            if (message.Attachments is not null && message.Attachments.Count != 0)
            {
                message.Attachments.ForEach(a => emailBuilder.WithAttachment(a.FileName, a.Content, a.ContentType));
            }

            using var httpRequest = new HttpRequestMessage(HttpMethod.Post, $"{_settings.Host}/email");
            httpRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _settings.ApiKey);
            httpRequest.Headers.Add("Idempotency-Key", message.Id.ToString());
            httpRequest.Content = new StringContent(emailBuilder.Build(), Encoding.UTF8, "application/json");

            using var response = await _http.SendAsync(httpRequest, ct);
            if (!response.IsSuccessStatusCode)
                throw new ExternalServiceException(
                    $"Resend {(int)response.StatusCode}: " +
                    await response.Content.ReadAsStringAsync(ct));

            _logger.LogInformation($"SendAsync -> Sent email: {message.Id}");
        }
    }
}