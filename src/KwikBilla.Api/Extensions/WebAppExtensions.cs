using Asp.Versioning;
using KwikBilla.Api.Endpoints;
using KwikBilla.Application.Abstractions;
using KwikBilla.Application.Settings;
using KwikBilla.Infrastructure;
using KwikBilla.Infrastructure.Identity;
using KwikBilla.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace KwikBilla.Api.Extensions
{
    public static class WebAppExtensions
    {
        public static WebApplication AddMiddlewares(this WebApplication app)
        {
            app.UseForwardedHeaders();
            app.UseStaticFiles();
            app.UseRouting();
            app.UseRateLimiter();

            app.GetRouteBuilder()
                .MapV1Endpoints()
                .MapV2Endpoints();

            app.MapSwagger();

            app.UseHttpsRedirection();
            app.RunMigrations();
            app.RunSeeders().Wait();
            app.MapFallbackToFile("index.html");
            return app;
        }

        static RouteGroupBuilder GetRouteBuilder(this WebApplication app)
        {
            var versions = app.NewApiVersionSet()
                .HasApiVersion(new ApiVersion(1))
                .HasApiVersion(new ApiVersion(2))
                .Build();

            return app.MapGroup("/api/v{version:apiVersion}")
                .WithApiVersionSet(versions);
        }

        static RouteGroupBuilder MapV1Endpoints(this RouteGroupBuilder api)
        {
            api.MapPingV1()
                .MapWhatsAppWebhookV1()
                .MapConfigV1()
                .MapPayoutV1()
                .MapCatalogueV1()
                .MapOnboardingV1()
                .MapStoreV1()
                .MapBusinessV1()
                .MapOrderReviewV1()
                .MapReceiptV1()
                .MapMyStoreV1()
                .MapDashboardV1()
                .MapPaystackWebhookV1();

            return api;
        }

        static RouteGroupBuilder MapV2Endpoints(this RouteGroupBuilder api)
        {
            api.MapPingV2();

            return api;
        }

        static WebApplication MapSwagger(this WebApplication app)
        {
            app.UseSwagger();
            app.UseSwaggerUI(o =>
            {
                foreach (var d in app.DescribeApiVersions())
                    o.SwaggerEndpoint($"/swagger/{d.GroupName}/swagger.json", d.GroupName);
            });

            return app;
        }

        static WebApplication RunMigrations(this WebApplication app)
        {
            if (!app.Environment.IsDevelopment())
            {
                using var scope = app.Services.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<KwikBillaDbContext>();
                db.Database.Migrate();
            }

            return app;
        }

        static async Task RunSeeders(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var roleManager = scope.ServiceProvider
                .GetRequiredService<RoleManager<IdentityRole<Guid>>>();

            var userManager = scope.ServiceProvider
                .GetRequiredService<UserManager<ApplicationUser>>();

            var identityService = scope.ServiceProvider
                .GetRequiredService<IIdentityService>();

            var settings = scope.ServiceProvider
                .GetRequiredService<IOptions<AppSettings>>();

            await Seeder.SeedAsync(roleManager, identityService, settings.Value);
        }
    }
}
