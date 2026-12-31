using KwikBilla.Application.Abstractions;
using KwikBilla.Application.Common.Response;
using KwikBilla.Application.Items;
using KwikBilla.Domain.Common;
using KwikBilla.Domain.Common.Extensions;
using Microsoft.EntityFrameworkCore;

namespace KwikBilla.Application.Orders.GetOrderItems
{
    public class GetStoreQueryHandler(IAppDbContext db) : IHandler<GetStoreQuery, ApiResponse<StorePageDto>>
    {
        public async Task<ApiResponse<StorePageDto>> Handle(GetStoreQuery q, CancellationToken ct)
        {
            var m = await db.Merchants
                .Where(x => x.PublicId == q.StoreId)
                .Select(x => new { x.Id, x.BusinessName, x.LogoUrl, x.Settings!.Currency })
                .FirstOrDefaultAsync(ct) ?? throw new NotFoundException("Store not found");

            const int size = 20;
            var page = Math.Clamp(q.Page, 1, 1000);
            var query = db.Items.AsNoTracking().Where(i => i.MerchantId == m.Id && i.IsAvailable);
            if (!string.IsNullOrWhiteSpace(q.Search))
            {
                var term = q.Search.Trim().ToLower();
                query = query.Where(i => i.Name.ToLower().Contains(term));
            }

            var items = await query.OrderBy(i => i.Name).ThenBy(i => i.Id)
                .Skip((page - 1) * size).Take(size + 1)
                .Select(i => new ItemDto(i.Id, i.PublicId, i.Name, i.Description,
                    i.Price, i.ImageUrl, i.IsAvailable))
                .ToListAsync(ct);

            return ApiResponse.Ok(new StorePageDto(m.BusinessName!, 
                m.LogoUrl!, 
                m.Currency.GetDescription(),
                new([.. items.Take(size)], page, items.Count > size)));
        }
    }
}
