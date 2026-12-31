using KwikBilla.Domain.Entities;
using System.Text;

namespace KwikBilla.Api.Extensions
{
    public static class HttpExtension
    {
        public static Guid MerchantId(this HttpContext http) =>
           ((AccessToken)http.Items[nameof(AccessToken)]!).ReferenceId;

        public static Guid OrderId(this HttpContext http) =>
            ((AccessToken)http.Items[nameof(AccessToken)]!).ReferenceId;

        public static async Task<string> ReadBody(this HttpRequest request)
        {
            request.EnableBuffering();

            using var reader = new StreamReader(
                request.Body,
                Encoding.UTF8,
                detectEncodingFromByteOrderMarks: false,
                leaveOpen: true);

            var body = await reader.ReadToEndAsync();

            request.Body.Position = 0;

            return body;
        }
    }
}
