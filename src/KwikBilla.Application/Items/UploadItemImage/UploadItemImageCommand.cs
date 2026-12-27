namespace KwikBilla.Application.Items.UploadItemImage
{
    public record UploadItemImageCommand(Guid MerchantId, Guid ItemId, byte[] Content);
}