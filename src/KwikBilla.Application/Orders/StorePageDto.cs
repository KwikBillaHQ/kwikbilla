using KwikBilla.Application.Common.Response;
using KwikBilla.Application.Items;

namespace KwikBilla.Application.Orders
{
    public record StorePageDto(string BusinessName, string LogoUrl, string Currency, PagedResult<ItemDto> Items);
}