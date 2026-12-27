using KwikBilla.Application.Abstractions;
using KwikBilla.Application.Common.Response;
using KwikBilla.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace KwikBilla.Application.Items.UpdateItem
{
    public class UpdateItemHandler(IAppDbContext db) : IHandler<UpdateItemCommand, ApiResponse<Guid>>
    {
        public async Task<ApiResponse<Guid>> Handle(UpdateItemCommand c, CancellationToken ct)
        {
            var item = await db.Items
                .FirstOrDefaultAsync(i => i.Id == c.ItemId && 
                    i.MerchantId == c.MerchantId, ct) ?? throw new NotFoundException("Item not found");

            item.Update(c.Name, c.Price, c.Description);
            item.SetAvailability(c.IsAvailable);
            await db.SaveChangesAsync(ct);
            return ApiResponse.Ok(item.Id);
        }
    }
}