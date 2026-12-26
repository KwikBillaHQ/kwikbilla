using KwikBilla.Domain.Common.Enums;

namespace KwikBilla.Application.Conversations
{
    public interface IConversationHandler
    {
        ConversationType Type { get; }
        Task HandleAsync(Guid id, string message, CancellationToken ct);
    }
}