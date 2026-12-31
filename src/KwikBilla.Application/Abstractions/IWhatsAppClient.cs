using KwikBilla.Application.Common.Models;

namespace KwikBilla.Application.Abstractions
{
    public interface IWhatsAppClient
    {
        Task<MediaFile?> DownloadMediaAsync(string mediaId, long maxBytes = 5242880, CancellationToken ct = default);
        Task<bool> SendAsync(object payload, CancellationToken ct = default);
        Task<string> UploadFileAsync(byte[] file, string fileName, CancellationToken ct = default);
    }
}