using KwikBilla.Api.Extensions;
using KwikBilla.Application;
using KwikBilla.Application.Abstractions;
using KwikBilla.Application.Common.Helpers;
using KwikBilla.Application.Common.Models.Email;
using KwikBilla.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApi()
    .AddApp()
    .AddInfra(builder.Configuration);

var app = builder.Build();
app.UseHttpLogging();
app.UseExceptionHandler();
app.AddMiddlewares();
if (app.Environment.IsDevelopment())
{
    app.MapGet("/dev/test-email", async (
        IEmailQueue queue, IAppDbContext db, CancellationToken ct) =>
    {
        var c = EmailQueueContent.Create("ojotobar@gmail.com",
            EmailTemplates.VerificationCode("Toba", "773372", 10));
        await queue.Enqueue(c);

        return Results.Ok("Email queued");
    });
}
app.Run();