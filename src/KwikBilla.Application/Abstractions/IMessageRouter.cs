using KwikBilla.Application.Messaging.Incoming;

namespace KwikBilla.Application.Abstractions
{
    public interface IMessageRouter
    {
        Task RouteAsync(IncomingMessage message, CancellationToken ct);
    }
}