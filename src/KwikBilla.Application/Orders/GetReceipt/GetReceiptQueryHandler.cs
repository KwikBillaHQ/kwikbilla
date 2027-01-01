using KwikBilla.Application.Abstractions;
using KwikBilla.Application.Common.Response;
using KwikBilla.Domain.Common;
using KwikBilla.Domain.Common.Enums;
using KwikBilla.Domain.Common.Extensions;
using Microsoft.EntityFrameworkCore;

namespace KwikBilla.Application.Orders.GetReceipt
{
    public class GetReceiptQueryHandler(IAppDbContext db) : IHandler<GetReceiptQuery, ApiResponse<ReceiptDto>>
    {
        public async Task<ApiResponse<ReceiptDto>> Handle(GetReceiptQuery request, CancellationToken ct)
        {
            var receipt = await db.Invoices
                .Where(i => i.PublicId == request.InvoiceId && i.Status == InvoiceStatus.Paid)
                .Join(db.Merchants, i => i.MerchantId, m => m.Id, (i, m) 
                    => new ReceiptDto(i.PublicId, 
                        m.BusinessName!, 
                        m.Settings!.Currency.GetDescription(), 
                        i.Amount, 
                        i.PaidAt!.Value))
                .FirstOrDefaultAsync(ct) ?? throw new NotFoundException("No paid receipt found");

            return ApiResponse.Ok(receipt);
        }
    }
}