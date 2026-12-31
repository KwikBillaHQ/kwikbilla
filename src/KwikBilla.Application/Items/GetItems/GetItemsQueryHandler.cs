using KwikBilla.Application.Abstractions;
using KwikBilla.Application.Common.Response;
using Microsoft.EntityFrameworkCore;

namespace KwikBilla.Application.Items.GetItems
{
    public class GetItemsQueryHandler(IAppDbContext db) : IHandler<GetItemsQuery, PagedResult<ItemDto>>
    {
        public async Task<PagedResult<ItemDto>> Handle(GetItemsQuery q, CancellationToken ct)
        {
            const int size = 20;
            var page = Math.Max(q.Page, 1);

            var items = await db.Items
                .AsNoTracking()
                .Where(i => i.MerchantId == q.MerchantId)
                .OrderBy(i => i.Name).ThenBy(i => i.Id)
                .Skip((page - 1) * size)
                .Take(size + 1)
                .Select(i => new ItemDto(i.Id, i.Name, i.PublicId, i.Description, i.Price, i.ImageUrl, i.IsAvailable))
                .ToListAsync(ct);

            return new PagedResult<ItemDto>([.. items.Take(size)], page, items.Count > size);
        }
    }
}