using KwikBilla.Application.Abstractions;
using KwikBilla.Application.Common.Models;
using KwikBilla.Application.Settings;
using KwikBilla.Domain.Common;
using KwikBilla.Domain.Common.Extensions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace KwikBilla.Infrastructure.Integrations.WhatsApp
{
    internal class WhatsAppClient(ILogger<WhatsAppClient> logger, 
        IOptions<AppSettings> options, 
        HttpClient http) : IWhatsAppClient
    {
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };
        private readonly ILogger<WhatsAppClient> _logger = logger;
        private readonly WhatsAppSetting _settings = options.Value.WhatsApp;
        private readonly HttpClient _http = http;

        public async Task<bool> SendAsync(object payload, CancellationToken ct = default)
        {
            var json = JsonSerializer.Serialize(payload, JsonOptions);

            using var req = new HttpRequestMessage(
                HttpMethod.Post,
                $"{_settings.CloudApiUrl}/{_settings.PhoneNumberId}/messages")
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            };

            req.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", _settings.AccessToken);

            using var res = await _http.SendAsync(req, ct);
            if (res.IsSuccessStatusCode)
            {
                _logger.LogInformation("[SendAsync] Message successfully sent.");
                return true;
            }

            var error = await res.Content.ReadAsStringAsync(ct);
            _logger.LogError($"[SendAsync] WhatsApp send failed. Status: {res.StatusCode}, Error: {error}");
            return false;
        }

        public async Task<MediaFile?> DownloadMediaAsync(string mediaId, long maxBytes = 5 * 1024 * 1024, CancellationToken ct = default)
        {
            _logger.LogInformation($"[DownloadMediaAsync] Downloading media file: {mediaId}.");
            var mediaUrl = await GetMediaUrlAsync(mediaId, ct);
            if (string.IsNullOrWhiteSpace(mediaUrl)) return null;

            using var request = new HttpRequestMessage(HttpMethod.Get, mediaUrl);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _settings.AccessToken);

            using var response = await _http.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, ct);
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogInformation($"[DownloadMediaFileAsync] Download failed for {mediaId}: {(int)response.StatusCode}.");
                return null;
            }

            if (response.Content.Headers.ContentLength > maxBytes) return null;

            var bytes = await response.Content.ReadAsByteArrayAsync(ct);
            if (bytes.Length == 0 || bytes.Length > maxBytes) return null;

            var contentType = response.Content.Headers.ContentType?.MediaType ?? bytes.DetectContentType();
            return new MediaFile(bytes, contentType);
        }

        public async Task<string> UploadFileAsync(byte[] file, string fileName, CancellationToken ct = default)
        {
            var fileData = new ByteArrayContent(file);
            fileData.Headers.ContentType = new MediaTypeHeaderValue(file.DetectContentType());

            using var request = new HttpRequestMessage(HttpMethod.Post,
                $"{_settings.CloudApiUrl}/{_settings.PhoneNumberId}/media")
            {
                Content = new MultipartFormDataContent
                {
                    { new StringContent("whatsapp"), "messaging_product" },
                    { fileData, "file", fileName }
                }
            };

            request.Headers.Authorization = new("Bearer", _settings.AccessToken);

            using var response = await _http.SendAsync(request, ct);
            var body = await response.Content.ReadAsStringAsync(ct);
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError($"Media upload failed: {body}");
                throw new ExternalServiceException($"Media upload failed.");
            }

            using var json = JsonDocument.Parse(body);
            return json.RootElement.GetProperty("id").GetString()!;
        }

        #region Private Methods
        private async Task<string> GetMediaUrlAsync(string mediaId, CancellationToken ct = default)
        {
            _logger.LogInformation($"[GetMediaUrlAsync] Retrieving media {mediaId} URL...");
            using var request = new HttpRequestMessage(HttpMethod.Get, $"{_settings.CloudApiUrl}/{mediaId}");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _settings.AccessToken);
            using var response = await _http.SendAsync(request, ct);

            if (!response.IsSuccessStatusCode)
            {
                return string.Empty;
            }

            var json = await response.Content.ReadAsStringAsync(ct);
            using var doc = JsonDocument.Parse(json);
            _logger.LogInformation($"[GetMediaUrlAsync] Media file {mediaId} URL successfully retrieved.");
            return doc.RootElement.GetProperty("url").GetString()!;
        }
        #endregion
    }
}