namespace KwikBilla.Application.Items.UploadLogo
{
    public record UploadLogoCommand(Guid MerchantId, byte[] Content);
}