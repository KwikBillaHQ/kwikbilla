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
app.AddMiddlewares();
app.MapGet("/", () => Results.Ok("ok"));
app.Run();