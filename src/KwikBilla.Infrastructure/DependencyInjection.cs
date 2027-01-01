using Amazon.Runtime;
using Amazon.S3;
using KwikBilla.Application.Abstractions;
using KwikBilla.Application.Common.Models.Documents;
using KwikBilla.Application.Settings;
using KwikBilla.Domain.Common.Enums;
using KwikBilla.Infrastructure.BackgroundJobs;
using KwikBilla.Infrastructure.BackgroundJobs.Helpers;
using KwikBilla.Infrastructure.Identity;
using KwikBilla.Infrastructure.Integrations.Documents;
using KwikBilla.Infrastructure.Integrations.Paystack;
using KwikBilla.Infrastructure.Integrations.Uploads;
using KwikBilla.Infrastructure.Integrations.WhatsApp;
using KwikBilla.Infrastructure.Notifications.Email;
using KwikBilla.Infrastructure.Notifications.Email.Interfaces;
using KwikBilla.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace KwikBilla.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfra(this IServiceCollection services, 
                IConfiguration configuration) => 
            services.AddContext(configuration)
                .AddJwt(configuration)
                .AddOptions(configuration)
                .AddIdentity()
                .AddServices()
                .AddMemoryCache()
                .AddAmazonS3();

        static IServiceCollection AddContext(this IServiceCollection services, IConfiguration configuration)
        {
            return services.AddDbContext<KwikBillaDbContext>(options =>
                options.UseNpgsql(configuration.GetConnectionString("DefaultConnection"),
                     m => m.MigrationsAssembly(typeof(KwikBillaDbContext).Assembly.FullName)))
                .AddScoped<IUnitOfWork, UnitOfWork>()
                .AddScoped<IAppDbContext>(provider => provider.GetRequiredService<KwikBillaDbContext>());
        }

        static IServiceCollection AddIdentity(this IServiceCollection services)
        {
            services
               .AddIdentityCore<ApplicationUser>(options =>
               {
                   options.User.RequireUniqueEmail = true;

                   options.Password.RequiredLength = 8;
                   options.Password.RequireDigit = true;
                   options.Password.RequireUppercase = true;
                   options.Password.RequireLowercase = true;
                   options.Password.RequireNonAlphanumeric = true;

                   options.Lockout.MaxFailedAccessAttempts = 3;
                   options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromHours(1);
               })
               .AddRoles<IdentityRole<Guid>>()
               .AddEntityFrameworkStores<KwikBillaDbContext>()
               .AddDefaultTokenProviders()
               .AddSignInManager();

            return services;
        }

        static IServiceCollection AddOptions(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddOptions<AppSettings>()
                .Bind(configuration)
                .Validate(s => s is not null)
                .Validate(s => s.WhatsApp is not null && 
                        !string.IsNullOrWhiteSpace(s.WhatsApp.VerifyToken) && 
                        !string.IsNullOrWhiteSpace(s.WhatsApp.AppSecret) &&
                        !string.IsNullOrWhiteSpace(s.WhatsApp.PhoneNumberId) &&
                        !string.IsNullOrWhiteSpace(s.WhatsApp.CloudApiUrl) &&
                        !string.IsNullOrWhiteSpace(s.WhatsApp.AccessToken),
                    "WhatsApp settings are missing")
                .Validate(s => s.Jwt is not null &&
                        !string.IsNullOrWhiteSpace(s.Jwt.Secret) &&
                        !string.IsNullOrWhiteSpace(s.Jwt.Audience) &&
                        !string.IsNullOrWhiteSpace(s.Jwt.Issuer) && 
                        s.Jwt.Expires > int.MinValue && 
                        s.Jwt.Expires < int.MaxValue, 
                     "Jwt settings are missing.")
                .Validate(s => s.Admin is not null &&
                        !string.IsNullOrWhiteSpace(s.Admin.Email) &&
                        !string.IsNullOrWhiteSpace(s.Admin.Phone) &&
                        !string.IsNullOrWhiteSpace(s.Admin.Password),
                     "Admin settings are missing.")
                .Validate(s => s.Paystack is not null &&
                        !string.IsNullOrWhiteSpace(s.Paystack.BaseUrl) &&
                        !string.IsNullOrWhiteSpace(s.Paystack.PublicKey) &&
                        !string.IsNullOrWhiteSpace(s.Paystack.PrivateKey),
                     "Paystack settings are missing.")
                .Validate(s => s.Resend is not null &&
                        !string.IsNullOrWhiteSpace(s.Resend.Host) &&
                        !string.IsNullOrWhiteSpace(s.Resend.ApiKey) &&
                        !string.IsNullOrWhiteSpace(s.Resend.NoReply) && 
                        !string.IsNullOrWhiteSpace(s.Resend.SupportEmail) && 
                        !string.IsNullOrWhiteSpace(s.Resend.PlatformName),
                     "Resend settings are missing.")
                .Validate(s => s.R2 is not null &&
                        !string.IsNullOrWhiteSpace(s.R2.SecretKey) &&
                        !string.IsNullOrWhiteSpace(s.R2.AccessKey) &&
                        !string.IsNullOrWhiteSpace(s.R2.Bucket) &&
                        !string.IsNullOrWhiteSpace(s.R2.AccountId) &&
                        !string.IsNullOrWhiteSpace(s.R2.PublicBaseUrl) && 
                        s.R2.Ttl > 0,
                     "Resend settings are missing.")
                .ValidateOnStart();
            return services.Configure<AppSettings>(configuration);
        }

        static IServiceCollection AddJwt(this IServiceCollection services, IConfiguration configuration)
        {
            var jwtOptions = configuration
                    .GetSection(JwtSetting.SectionName)
                    .Get<JwtSetting>()!;

            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwtOptions.Issuer,

                    ValidateAudience = true,
                    ValidAudience = jwtOptions.Audience,

                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.Secret)),

                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.FromMinutes(1)
                };
            });

            return services.AddAuthorization();
        }

        static IServiceCollection AddServices(this IServiceCollection services)
        {
            services.AddHttpClient<IWhatsAppClient, WhatsAppClient>();
            services.AddHttpClient<IPaystackClient, PaystackClient>();
            services.AddHttpClient<IResendClient, ResendClient>();

            return services
                .AddScoped<IIdentityService, IdentityService>()
                .AddScoped<IMerchantRegistration, IdentityService>()
                .AddScoped<IMessageRouter, MessageRouter>()
                .AddScoped<IWebhookInbox, WebhookInbox>()
                .AddScoped<IEmailQueue, EmailQueue>()
                .AddSingleton<IFileStorage, R2FileStorage>()
                .AddScoped<ITemplateRenderer, ScribanTemplateRenderer>()
                .AddScoped<IPdfGenerator<InvoicePdf>, InvoicePdfGenerator>()
                .AddScoped<InvoiceSender>()
                .AddScoped<PaymentLinkService>()
                .AddScoped<InvoiceDocumentBuilder>()
                .AddHttpClient()
                .AddHostedService<InboxMessageProcessor>()
                .AddHostedService<EmailProcessor>()
                .AddHostedService<SubaccountProcessor>()
                .AddHostedService<InvoiceDeliveryProcessor>()
                .AddKeyedScoped<IInboxMessageHandler, PaystackMessageHandler>(WebhookSource.Paystack)
                .AddKeyedScoped<IInboxMessageHandler, WhatsAppMessageHandler>(WebhookSource.WhatsApp);
        }

        static IServiceCollection AddAmazonS3(this IServiceCollection services)
        {
            services.AddSingleton<IAmazonS3>(sp =>
            {
                var r2 = sp.GetRequiredService<IOptions<AppSettings>>().Value.R2;

                return new AmazonS3Client(
                    new BasicAWSCredentials(r2.AccessKey, r2.SecretKey),
                    new AmazonS3Config
                    {
                        ServiceURL = $"https://{r2.AccountId}.r2.cloudflarestorage.com",
                        AuthenticationRegion = "auto"
                    });
            });

            return services;
        }
    }
}