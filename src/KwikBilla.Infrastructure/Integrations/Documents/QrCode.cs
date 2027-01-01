using KwikBilla.Application.Common.Helpers;
using QRCoder;

namespace KwikBilla.Infrastructure.Integrations.Documents
{
    public static class QrCode
    {
        public static byte[] Png(string text)
        {
            using var generator = new QRCodeGenerator();
            using var data = generator.CreateQrCode(text, QRCodeGenerator.ECCLevel.Q);
            return new PngByteQRCode(data).GetGraphic(20);
        }
    }
}