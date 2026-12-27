
namespace KwikBilla.Application.Abstractions
{
    public interface IFileStorage
    {
        Task<string> UploadAsync(string key, byte[] content, CancellationToken ct);
    }
}