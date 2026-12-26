using KwikBilla.Application.Abstractions;
using KwikBilla.Application.Settings;
using KwikBilla.Domain.Common.Extensions;
using Microsoft.Extensions.Options;

namespace KwikBilla.Application.Common.Helpers
{
    internal class CryptoService(IOptions<AppSettings> options) : ICryptoService
    {
        private readonly string _key = options.Value.Jwt.Secret;

        public string Hash(string text) =>
            CryptoExtensions.Hash(text, _key);

        public string Encrypt(string text) => 
            CryptoExtensions.Encrypt(text, _key);

        public string Decrypt(string text) =>
            CryptoExtensions.Decrypt(text, _key);

        public string Generate(bool forNumbers) => 
            forNumbers ? 
                CryptoExtensions.GenerateOtp() : 
                CryptoExtensions.GenerateToken();
    }
}