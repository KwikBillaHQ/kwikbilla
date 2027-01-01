using KwikBilla.Application.Abstractions;
using KwikBilla.Application.Common.Models.Documents;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.Globalization;

namespace KwikBilla.Infrastructure.Integrations.Documents
{
    internal class InvoicePdfGenerator : IPdfGenerator<InvoicePdf>
    {
        private const string Ink = "#0B2E2B",
            Muted = "#47625F",
            Mist = "#E8F1EF",
            Line = "#DCE7E5",
            Orange = "#EA580C",
            White = "#FFFFFF";

        static InvoicePdfGenerator() => QuestPDF.Settings.License = LicenseType.Community;

        public byte[] Generate(InvoicePdf data)
        {
            static string Num(decimal v) => v.ToString("N2", CultureInfo.InvariantCulture);

            return Document.Create(doc => doc.Page(page =>
            {
                page.Size(PageSizes.A5);
                page.Margin(0);
                page.DefaultTextStyle(t => t.FontSize(11).FontColor(Ink));

                page.Content().Column(col =>
                {
                    col.Item().Background(Ink).Padding(28).Column(h =>
                    {
                        h.Spacing(18);
                        h.Item().Row(r =>
                        {
                            var logo = r.ConstantItem(40).Height(40);
                            if (data.Logo is not null)
                                logo.Image(data.Logo).FitArea();
                            else
                                logo.Background(White).CornerRadius(8).AlignCenter().AlignMiddle()
                                    .Text(data.BusinessName[..1].ToUpper()).Bold().FontSize(18);

                            r.RelativeItem().PaddingLeft(10).AlignMiddle()
                                .Text(data.BusinessName).FontSize(16).Bold().FontColor(White);
                            r.ConstantItem(100).AlignMiddle().AlignRight()
                                .Text(data.InvoiceId).FontColor(White);
                        });
                        h.Item().Column(a =>
                        {
                            a.Item().Text(data.Paid ? "Amount paid" : "Amount due").FontColor(White);
                            a.Item().Text($"{data.Currency} {Num(data.Total)}")
                                .FontSize(30).Bold().FontColor(White);
                            a.Item().PaddingTop(6).AlignLeft().Background(data.Paid ? Mist : Orange).CornerRadius(10)
                                .PaddingHorizontal(12).PaddingVertical(3).Text(data.Paid ? "Paid" : "Unpaid").Bold();
                        });
                    });

                    col.Item().Padding(28).Column(b =>
                    {
                        b.Spacing(14);
                        b.Item().Row(r =>
                        {
                            r.RelativeItem().Text(t =>
                            {
                                t.Line("Billed to").FontSize(9).FontColor(Muted);
                                t.Span(data.CustomerName).Bold();
                            });
                            r.RelativeItem().AlignRight().Text(t =>
                            {
                                t.Line("Issued").FontSize(9).FontColor(Muted);
                                t.Span(data.Date.ToString("dd MMM yyyy", CultureInfo.InvariantCulture)).Bold();
                            });
                        });

                        b.Item().Table(table =>
                        {
                            table.ColumnsDefinition(c =>
                            {
                                c.RelativeColumn(); c.ConstantColumn(35);
                                c.ConstantColumn(80); c.ConstantColumn(80);
                            });
                            table.Header(h =>
                            {
                                IContainer Head() => h.Cell().BorderBottom(1.5f)
                                    .BorderColor(Ink).PaddingVertical(6);
                                Head().Text("Item").FontColor(Muted);
                                Head().AlignRight().Text("Qty").FontColor(Muted);
                                Head().AlignRight().Text("Price").FontColor(Muted);
                                Head().AlignRight().Text("Amount").FontColor(Muted);
                            });
                            foreach (var l in data.Lines)
                            {
                                IContainer Cell() => table.Cell().BorderBottom(1)
                                    .BorderColor(Line).PaddingVertical(7);
                                Cell().Text(l.Name);
                                Cell().AlignRight().Text($"{l.Quantity}");
                                Cell().AlignRight().Text(Num(l.UnitPrice));
                                Cell().AlignRight().Text(Num(l.Quantity * l.UnitPrice));
                            }
                        });

                        void Sum(string label, decimal value, bool bold = false) =>
                            b.Item().Row(r =>
                            {
                                var a = r.RelativeItem().Text(label);
                                var v = r.ConstantItem(120).AlignRight().Text(Num(value));
                                if (bold) { a.Bold().FontSize(14); v.Bold().FontSize(14); }
                            });

                        Sum("Subtotal", data.Total - data.DeliveryFee);
                        if (data.DeliveryFee > 0) Sum("Delivery", data.DeliveryFee);
                        Sum("Total", data.Total, bold: true);

                        if (!data.Paid)
                            b.Item()
                                .Background(Mist)
                                .CornerRadius(8)
                                .Padding(12)
                                .AlignCenter()
                                .Text("Pay securely with the Pay now button on WhatsApp");

                        if (data.Qr is not null)
                            b.Item().AlignCenter().Column(q =>
                            {
                                q.Item().Width(90).Image(data.Qr);
                                q.Item().AlignCenter().Text("Scan to verify").FontSize(9).FontColor(Muted);
                            });
                    });
                });

                page.Footer().PaddingBottom(16).AlignCenter()
                    .Text("Powered by KwikBilla").FontSize(9).FontColor(Muted);
            })).GeneratePdf();
        }
    }
}