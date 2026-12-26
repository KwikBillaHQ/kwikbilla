using Asp.Versioning;
using KwikBilla.Api.Middlewares;
using Microsoft.OpenApi.Models;
using System.Reflection;

namespace KwikBilla.Api.Extensions
{
    public static class ServiceExtensions
    {
        public static IServiceCollection AddApi(this IServiceCollection services) 
            => services
                .AddSwaggerDocs()
                .AddExceptionHandler()
                .AddVersioning();
        static IServiceCollection AddSwaggerDocs(this IServiceCollection services)
        {
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen(opt =>
            {
                var file = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
                opt.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, file));
                opt.UseInlineDefinitionsForEnums();

                foreach (var version in new[] { "v1", "v2" })
                {
                    var description = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Docs", $"docs_{version}.md"));
                    opt.SwaggerDoc(version, new OpenApiInfo
                    {
                        Title = "KwikBilla API",
                        Version = version,
                        Description = description,
                        Contact = new OpenApiContact
                        {
                            Name = "KwikBilla",
                            Url = new Uri("https://github.com/kwikbilla")
                        }
                    });
                }

                opt.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    Description = "Paste the JWT only, without 'Bearer'"
                });

                opt.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        }
                    },
                    Array.Empty<string>()
                }
            });
            });

            return services;
        }

        static IServiceCollection AddVersioning(this IServiceCollection services)
        {
            services
                .AddApiVersioning(o =>
                {
                    o.DefaultApiVersion = new ApiVersion(1);
                    o.ReportApiVersions = true;
                })
                .AddApiExplorer(o =>
                {
                    o.GroupNameFormat = "'v'VVV";
                    o.SubstituteApiVersionInUrl = true;
                });

            return services;
        }

        static IServiceCollection AddExceptionHandler(this IServiceCollection services)
        {
            services.AddExceptionHandler<GlobalExceptionHandler>();
            services.AddProblemDetails();
            services.AddHttpLogging(o => o.LoggingFields =
                Microsoft.AspNetCore.HttpLogging.HttpLoggingFields.RequestMethod |
                Microsoft.AspNetCore.HttpLogging.HttpLoggingFields.RequestPath |
                Microsoft.AspNetCore.HttpLogging.HttpLoggingFields.ResponseStatusCode |
                Microsoft.AspNetCore.HttpLogging.HttpLoggingFields.Duration);

            return services;
        }
    }
}