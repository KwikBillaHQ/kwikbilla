using KwikBilla.Application.Abstractions;
using KwikBilla.Application.Common.Response;
using KwikBilla.Domain.Entities;

namespace KwikBilla.Application.Items.CreateItem
{
    public class CreateItemHandler(IAppDbContext db) : IHandler<CreateItemCommand, ApiResponse<Guid>>
    {
        public async Task<ApiResponse<Guid>> Handle(CreateItemCommand c, CancellationToken ct)
        {
            var item = Item.Create(c.MerchantId, c.Name, c.Price, c.Description);
            db.Items.Add(item);
            await db.SaveChangesAsync(ct);
            return ApiResponse.Ok(item.Id);
        }
    }
}