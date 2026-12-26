using KwikBilla.Application.Abstractions;
using KwikBilla.Application.Common.Decorators;
using KwikBilla.Application.Common.Helpers;
using KwikBilla.Application.Conversations;
using KwikBilla.Application.Messaging;
using KwikBilla.Application.Security;
using Microsoft.Extensions.DependencyInjection;

namespace KwikBilla.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApp(this IServiceCollection services)
            => services.AddHandlers()
                .AddScoped<MainMenu>()
                .AddScoped<IConversationHandler, OnboardingConversation>()
                .AddSingleton<ICryptoService, CryptoService>()
            .AddScoped<ITokenService, TokenService>();

        static IServiceCollection AddHandlers(this IServiceCollection services)
        {
            services.Scan(s => s.FromAssemblyOf<AppAssembleMarker>()
                .AddClasses(c => c.AssignableTo(typeof(IHandler<,>))
                    .Where(t => !t.IsGenericType))
                .AsImplementedInterfaces()
                .WithScopedLifetime());

            services.TryDecorate(typeof(IHandler<,>), typeof(ValidationDecorator<,>));
            services.TryDecorate(typeof(IHandler<,>), typeof(LoggingDecorator<,>)); // outermost

            return services;
        }
    }
}