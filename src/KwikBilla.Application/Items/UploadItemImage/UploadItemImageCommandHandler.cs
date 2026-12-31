using KwikBilla.Application.Abstractions;
using KwikBilla.Application.Common.Helpers;
using KwikBilla.Application.Common.Response;
using KwikBilla.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace KwikBilla.Application.Items.UploadItemImage
{
    public class UploadItemImageCommandHandler(IAppDbContext db, IFileStorage storage) : IHandler<UploadItemImageCommand, ApiResponse<string>>
    {
        public async Task<ApiResponse<string>> Handle(UploadItemImageCommand c, CancellationToken ct)
        {
            var item = await db.Items
                .FirstOrDefaultAsync(i => i.Id == c.ItemId && i.MerchantId == c.MerchantId, ct) ?? 
                    throw new NotFoundException("Item not found");

            item.SetImage(await storage.UploadAsync($"{UploadFolders.Image}/items/{item.Id}", c.Content, ct));
            await db.SaveChangesAsync(ct);
            return ApiResponse.Ok(item.ImageUrl!);
        }
    }
}