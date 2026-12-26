using System.Security.Cryptography;

namespace KwikBilla.Domain.Common.Extensions
{
    public static class MerchantPublicId
    {
        private const string Alphabet = "ABCDEFGHJKMNPQRSTUVWXYZ23456789";

        public static string New(int length = 6) =>
            "KB-" + RandomNumberGenerator.GetString(Alphabet, length);
    }
}
