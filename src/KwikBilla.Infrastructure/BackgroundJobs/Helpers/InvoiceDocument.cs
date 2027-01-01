namespace KwikBilla.Infrastructure.BackgroundJobs.Helpers
{
    public record InvoiceDocument(byte[] Pdf, string BusinessName, string Currency);
}