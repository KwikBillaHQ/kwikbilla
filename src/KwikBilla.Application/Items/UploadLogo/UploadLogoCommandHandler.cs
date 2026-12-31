using KwikBilla.Application.Abstractions;
using KwikBilla.Application.Common.Helpers;
using KwikBilla.Application.Common.Response;
using KwikBilla.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace KwikBilla.Application.Items.UploadLogo
{
    public class UploadLogoCommandHandler(IAppDbContext db, IFileStorage storage) 
        : IHandler<UploadLogoCommand, ApiResponse<string>>
    {
        public async Task<ApiResponse<string>> Handle(UploadLogoCommand c, CancellationToken ct)
        {
            var merchant = await db.Merchants
                .FirstOrDefaultAsync(m => m.Id == c.MerchantId, ct) ?? 
                    throw new NotFoundException("Merchant not found");

            merchant.SetLogo(await storage.UploadAsync($"{UploadFolders.Image}/logos/{merchant.Id}", c.Content, ct));
            await db.SaveChangesAsync(ct);
            return ApiResponse.Ok(merchant.LogoUrl!);
        }
    }
}