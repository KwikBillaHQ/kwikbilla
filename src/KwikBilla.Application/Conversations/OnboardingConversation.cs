using KwikBilla.Application.Abstractions;
using KwikBilla.Application.Messaging.Outgoing.WhatsApp;
using KwikBilla.Application.Security;
using KwikBilla.Application.Settings;
using KwikBilla.Domain.Common.Enums;
using KwikBilla.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace KwikBilla.Application.Conversations
{
    internal class OnboardingConversation : IConversationHandler
    {
        private readonly Dictionary<OnboardingStep, Func<Guid, string, string, CancellationToken, Task>> _handlers;
        private readonly IAppDbContext _db;
        private readonly ICryptoService _cryptoService;
        private readonly IWhatsAppClient _whatsApp;
        private readonly ITokenService _tokenService;
        private readonly string _clientBaseUrl;

        public ConversationType Type => ConversationType.Onboarding;

        public OnboardingConversation(IAppDbContext db, 
            ICryptoService cryptoService, 
            IWhatsAppClient whatsApp, 
            IOptions<AppSettings> options, 
            ITokenService tokenService)
        {
            _handlers = GetSteps();
            _db = db;
            _cryptoService = cryptoService;
            _whatsApp = whatsApp;
            _tokenService = tokenService;
            _clientBaseUrl = options.Value.Admin.ClientBaseUrl;
        }

        public async Task HandleAsync(Guid id, string message, CancellationToken ct)
        {
            var conversation = await _db.Conversations
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id ==  id, 
                    ct);

            if (conversation == null) return;

            var session = await _db.OnboardingSessions
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.ConversationId == id, 
                    ct);

            if (session is null)
            {
                _db.OnboardingSessions.Add(session = OnboardingSession.For(id));
                await _db.SaveChangesAsync(ct);
            }

            if(_handlers.TryGetValue(session.CurrentStep, out var handler))
            {
                await handler(session.Id, conversation.PhoneNumber, message, ct);
            }
        }

        public async Task HandleStart(Guid sessionId, string phone, string message, CancellationToken ct)
        {
            var session = await _db.OnboardingSessions
                .FirstOrDefaultAsync(s => s.Id == sessionId, 
                    ct);

            if (session is null) return;

            var token  = await _tokenService.IssueAsync(AccessTokenType.Onboarding, 
                session.Id, 
                TimeSpan.FromHours(1), 
                false, 
                ct);

            session.MoveTo(OnboardingStep.PendingVerification);
            await _db.SaveChangesAsync(ct);

            var request = new WhatsAppInteractiveRequest(phone)
                .WithInteraction("Welcome to KwikBilla! Tap below to set up your business.")
                .WithCTA($"{_clientBaseUrl}/onboarding#token={token}", "Complete setup");

            await _whatsApp.SendAsync(request, ct);

        }

        public async Task HandleCompletion(Guid sessionId, string phone, string message, CancellationToken ct)
        {
            await Task.CompletedTask;
        }

        Dictionary<OnboardingStep, Func<Guid, string, string, CancellationToken, Task>> GetSteps()
        {
            return new()
            {
                [OnboardingStep.Start] = HandleStart,
                [OnboardingStep.Complete] = HandleCompletion,
            };
        }
    }
}