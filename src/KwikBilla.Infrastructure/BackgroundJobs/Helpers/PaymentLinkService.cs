using KwikBilla.Application.Abstractions;
using KwikBilla.Application.Common.Models.Paystack;
using KwikBilla.Domain.Common;
using KwikBilla.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace KwikBilla.Infrastructure.BackgroundJobs.Helpers
{
    internal class PaymentLinkService(IAppDbContext db, IPaystackClient paystack)
    {
        public async Task<string> GetOrCreateAsync(Invoice invoice, CancellationToken ct)
        {
            if (invoice.PaymentUrl is not null) return invoice.PaymentUrl;

            var subaccount = await db.Merchants.Where(m => m.Id == invoice.MerchantId)
                .Select(m => m.PayoutAccount!.SubaccountCode)
                .FirstOrDefaultAsync(ct)
                ?? throw new ConflictException("Merchant has no subaccount");

            var result = await paystack.ChargeAsync(PaystackChargeRequest.Create(
                $"{invoice.CustomerPhone}@customers.kwikbilla.com",
                invoice.Amount, invoice.PublicId, subaccount), ct);

            if (!result.Success)
                throw new ExternalServiceException("Payment initialization failed");

            invoice.SetPaymentUrl(result.Data!.Data.AuthorizationUrl);
            await db.SaveChangesAsync(ct);
            return invoice.PaymentUrl!;
        }
    }
}