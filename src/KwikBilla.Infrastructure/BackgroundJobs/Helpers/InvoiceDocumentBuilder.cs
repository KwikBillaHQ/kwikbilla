using KwikBilla.Application.Abstractions;
using KwikBilla.Application.Common.Models.Documents;
using KwikBilla.Application.Orders;
using KwikBilla.Domain.Common.Extensions;
using KwikBilla.Domain.Entities;
using KwikBilla.Infrastructure.Integrations.Documents;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace KwikBilla.Infrastructure.BackgroundJobs.Helpers
{
    internal class InvoiceDocumentBuilder(
        IAppDbContext db,
        IPdfGenerator<InvoicePdf> pdfs,
        IHttpClientFactory httpFactory,
        ILogger<InvoiceDocumentBuilder> logger)
    {
        public async Task<InvoiceDocument> BuildAsync(Invoice invoice, string? verifyUrl, CancellationToken ct)
        {
            var merchant = await db.Merchants.Where(m => m.Id == invoice.MerchantId)
                .Select(m => new { m.BusinessName, m.LogoUrl, m.Settings!.Currency })
                .FirstAsync(ct);

            var order = await db.Orders
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.Id == invoice.OrderId, ct);

            var lines = order?.Items
                .Select(i => new ReviewLine(i.Name, i.Quantity, i.UnitPrice))
                .ToList() ?? [];

            var logo = await LoadLogoAsync(merchant.LogoUrl, ct);
            var currency = merchant.Currency.GetDescription();

            var model = verifyUrl is null
                ? new InvoicePdf(invoice.PublicId, merchant.BusinessName!, invoice.CustomerName,
                    currency, invoice.CreatedAt, lines, order?.DeliveryFee ?? 0, invoice.Amount, logo)
                : new InvoicePdf(invoice.PublicId, merchant.BusinessName!, invoice.CustomerName,
                    currency, invoice.CreatedAt, lines, order?.DeliveryFee ?? 0, invoice.Amount, logo,
                    true, QrCode.Png(verifyUrl));

            return new(pdfs.Generate(model), merchant.BusinessName!, currency);
        }

        private async Task<byte[]?> LoadLogoAsync(string? url, CancellationToken ct)
        {
            if (url is null) return null;
            try
            {
                return await httpFactory.CreateClient().GetByteArrayAsync(url, ct);
            }
            catch (Exception ex) when (!ct.IsCancellationRequested)
            {
                logger.LogWarning(ex, "Logo could not be loaded");
                return null;
            }
        }
    }
}