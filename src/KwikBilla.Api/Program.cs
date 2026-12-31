using KwikBilla.Api.Extensions;
using KwikBilla.Application;
using KwikBilla.Application.Abstractions;
using KwikBilla.Application.Common.Models.Documents;
using KwikBilla.Domain.Entities;
using KwikBilla.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApi()
    .AddApp()
    .AddInfra(builder.Configuration);

var app = builder.Build();
app.UseHttpLogging();
app.UseExceptionHandler();
app.MapGet("/dev/test-pdf", async (IPdfGenerator<InvoicePdf> pdfs, HttpClient http, CancellationToken ct) =>
{
    var logo = await http.GetByteArrayAsync("https://cdn.dev.kwikbilla.com/images/logos/425df2b3-39f3-492a-918d-a3bf30009f95?v=639342228119136915", ct);
    var pdf = pdfs.Generate(new("INV-TEST1234", "KwikSoft", "Toba Ojo",
        "NGN", DateTime.UtcNow,
        [new("Chocolate cake", 1, 25000m), new("Meat pie", 6, 800m)],
        1500m, 31300m, logo));

    return Results.File(pdf, "application/pdf", "test-invoice.pdf");
});
app.AddMiddlewares();
app.MapGet("/", () => Results.Ok("ok"));
app.Run();