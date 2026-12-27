using System.Security.Cryptography;

namespace KwikBilla.Domain.Common.Extensions
{
    public static class PublicIdGenerator
    {
        private const string Alphabet = "ABCDEFGHJKMNPQRSTUVWXYZ23456789";

        public static string Item() => New("ITM", 8);
        public static string Order() => New("ORD", 8);
        public static string Invoice() => New("INV", 8);
        public static string Merchant() => New("KB", 6);

        static string New(string prefix, int length) => 
            $"{prefix}-{RandomNumberGenerator.GetString(Alphabet, length)}";
    }
}