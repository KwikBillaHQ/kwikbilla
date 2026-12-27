using Amazon.S3;
using Amazon.S3.Model;
using KwikBilla.Application.Abstractions;
using KwikBilla.Application.Settings;
using KwikBilla.Domain.Common.Extensions;
using Microsoft.Extensions.Options;

namespace KwikBilla.Infrastructure.Integrations.Uploads
{
    internal class R2FileStorage(IOptions<AppSettings> options, IAmazonS3 s3) : IFileStorage
    {
        private readonly R2Setting _settings = options.Value.R2;

        public async Task<string> UploadAsync(string key, byte[] content, CancellationToken ct)
        {
            using var stream = new MemoryStream(content);

            await s3.PutObjectAsync(new PutObjectRequest
            {
                BucketName = _settings.Bucket,
                Key = key,
                InputStream = stream,
                ContentType = content.DetectContentType(),
                DisablePayloadSigning = true,
                DisableDefaultChecksumValidation = true
            }, ct);

            return $"{_settings.PublicBaseUrl.TrimEnd('/')}/{key}?v={DateTime.UtcNow.Ticks}";
        }
    }
}