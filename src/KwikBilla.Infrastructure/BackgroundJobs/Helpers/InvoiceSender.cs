using KwikBilla.Application.Abstractions;
using KwikBilla.Application.Messaging.Outgoing.WhatsApp;
using KwikBilla.Application.Settings;
using KwikBilla.Domain.Common.Extensions;
using KwikBilla.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System.Globalization;

namespace KwikBilla.Infrastructure.BackgroundJobs.Helpers
{
    internal class InvoiceSender(IAppDbContext db,
        PaymentLinkService paymentLinks,
        InvoiceDocumentBuilder documents,
        IWhatsAppClient whatsApp,
        IOptions<AppSettings> options)
    {
        public async Task<bool> SendInvoiceAsync(Invoice invoice, CancellationToken ct)
        {
            var paymentUrl = await paymentLinks.GetOrCreateAsync(invoice, ct);
            var doc = await documents.BuildAsync(invoice, verifyUrl: null, ct);

            var message = $"""
            Hello {invoice.CustomerName.FirstWord()}, you have an invoice *{invoice.PublicId}* from *{doc.BusinessName}* for {doc.Currency} {invoice.Amount:N2}.

            Your invoice is attached. Tap below to pay securely.
            """;

            return await SendDocumentAsync(invoice, doc.Pdf, $"{invoice.PublicId}.pdf",
                message, paymentUrl, "Pay now", ct);

            //var accessCode = new Uri(paymentUrl).Segments[^1].TrimEnd('/');
            //return await SendDocumentAsync(invoice, doc.Pdf,
            //    $"{invoice.PublicId}_paid.pdf",
            //    doc.BusinessName,
            //    doc.Currency,
            //    WhatsAppTemplates.PaymentRequest,
            //    accessCode,
            //    ct);
        }

        public async Task<bool> SendReceiptAsync(Invoice invoice, CancellationToken ct)
        {
            var verifyUrl = $"{options.Value.Admin.ClientBaseUrl}/r/{invoice.PublicId}";
            var doc = await documents.BuildAsync(invoice, verifyUrl, ct);

            var message = $"""
                Payment received ✅
                Thank you, {invoice.CustomerName.FirstWord()}. *{doc.BusinessName}* has received {doc.Currency} {invoice.Amount:N2} for invoice {invoice.PublicId}.
                Your receipt is attached.
                """;

            return await SendDocumentAsync(invoice, doc.Pdf, $"{invoice.PublicId}_paid.pdf",
                message, verifyUrl, "Verify receipt", ct);

            //return await SendDocumentAsync(invoice, doc.Pdf,
            //    $"{invoice.PublicId}_paid.pdf",
            //    doc.BusinessName,
            //    doc.Currency,
            //    WhatsAppTemplates.PaymentReceipt,
            //    invoice.PublicId,
            //    ct);
        }

        public async Task<bool> NotifyMerchantAsync(Invoice invoice, CancellationToken ct)
        {
            var merchant = await db.Merchants.Where(m => m.Id == invoice.MerchantId)
                .Select(m => new { m.Settings!.Currency, m.WhatsAppNumber })
                .FirstAsync(ct);

            var orderId = await db.Orders.Where(o => o.Id == invoice.OrderId)
                .Select(o => o.PublicId)
                .FirstOrDefaultAsync(ct);

            var subject = orderId is null ? $"invoice {invoice.PublicId}" : $"order {orderId}";

            return await whatsApp.SendAsync(new WhatsAppInteractiveRequest(merchant.WhatsAppNumber)
                .WithText($"💰 {invoice.CustomerName} paid {merchant.Currency.GetDescription()} {invoice.Amount:N2} for {subject}. " +
                          "You can now fulfil it."), ct);

            //return await whatsApp.SendAsync(
            //    new WhatsAppTemplateRequest(merchant.WhatsAppNumber, WhatsAppTemplates.PaymentAlert)
            //        .WithBody(invoice.CustomerName,
            //            merchant.Currency.GetDescription(),
            //            $"{invoice.Amount:N2}",
            //            subject), ct);
        }

        private async Task<bool> SendDocumentAsync(Invoice invoice, byte[] pdf, string fileName,
            string message, string url, string button, CancellationToken ct)
        {
            var mediaId = await whatsApp.UploadFileAsync(pdf, fileName, ct);

            return await whatsApp.SendAsync(
                new WhatsAppInteractiveRequest(invoice.CustomerPhone)
                    .WithInteraction(message)
                    .WithCTA(url, button)
                    .WithDocumentHeader(mediaId, fileName), ct);
        }

        async Task<bool> SendDocumentAsync(Invoice invoice, byte[] pdf, string fileName, string businessName,
            string currency, string templateName, string ctaParam, CancellationToken ct = default)
        {
            var mediaId = await whatsApp.UploadFileAsync(pdf, fileName, ct);
            return await whatsApp.SendAsync(
                   new WhatsAppTemplateRequest(invoice.CustomerPhone, templateName)
                       .WithDocument(mediaId, fileName)
                       .WithBody(invoice.CustomerName,
                           invoice.PublicId,
                           businessName,
                           currency,
                           invoice.Amount.ToString("N2", CultureInfo.InvariantCulture))
                       .WithCTAButton(ctaParam), ct);
        }
    }
}