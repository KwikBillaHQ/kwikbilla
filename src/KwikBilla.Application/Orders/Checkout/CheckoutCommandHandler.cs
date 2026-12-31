using KwikBilla.Application.Abstractions;
using KwikBilla.Application.Common.Response;
using KwikBilla.Application.Settings;
using KwikBilla.Domain.Common;
using KwikBilla.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace KwikBilla.Application.Orders.Checkout
{
    public class CheckoutHandler(IAppDbContext db, 
        IOptions<AppSettings> options) : IHandler<CheckoutCommand, ApiResponse<CheckoutResult>>
    {
        public readonly string _publicNumber = options.Value.WhatsApp.PublicNumber;

        public async Task<ApiResponse<CheckoutResult>> Handle(CheckoutCommand command, CancellationToken ct)
        {
            var merchantId = await db.Merchants
                .Where(m => m.PublicId == command.StoreId)
                .Select(m => (Guid?)m.Id).FirstOrDefaultAsync(ct) ?? throw new NotFoundException("Store not found");

            var ids = command.Items.Select(l => l.ItemId).ToList();
            var items = await db.Items
                .Where(i => ids.Contains(i.Id) && i.MerchantId == merchantId && i.IsAvailable)
                .ToDictionaryAsync(i => i.Id, ct);
            if (items.Count != ids.Count)
                throw new ConflictException("Some items are no longer available. Refresh the page.");

            var order = Order.Create(merchantId, command.CustomerName, command.Note);
            foreach (var line in command.Items)
                order.AddItem(items[line.ItemId], line.Quantity);

            db.Orders.Add(order);
            await db.SaveChangesAsync(ct);

            var url = $"https://wa.me/{_publicNumber}?text={Uri.EscapeDataString($"Confirm {order.PublicId}")}";
            return ApiResponse.Ok(new CheckoutResult(order.PublicId, url));
        }
    }
}