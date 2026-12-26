namespace KwikBilla.Application.Abstractions
{
    public interface ICryptoService
    {
        string Decrypt(string text);
        string Encrypt(string text);
        string Generate(bool forNumbers);
        string Hash(string text);
    }
}