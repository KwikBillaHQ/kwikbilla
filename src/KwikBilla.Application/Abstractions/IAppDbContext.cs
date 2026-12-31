using KwikBilla.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace KwikBilla.Application.Abstractions
{
    public interface IAppDbContext
    {
        DbSet<InboxMessage> InboxMessages { get; }
        DbSet<Merchant> Merchants { get; }
        DbSet<MerchantSettings> MerchantSettings { get; }
        DbSet<PayoutAccount> PayoutAccounts { get; }
        DbSet<ProcessedEvent> ProcessedEvents { get; }
        DbSet<WhatsAppMessageStatus> WhatsAppMessageStatuses { get; }
        DbSet<Conversation> Conversations { get; }
        DbSet<OnboardingSession> OnboardingSessions { get; }
        DbSet<AccessToken> AccessTokens { get; }
        DbSet<EmailMessage> EmailMessages { get; }
        DbSet<EmailAttachment> EmailAttachments { get; }
        DbSet<EmailVerification> EmailVerifications { get; }
        DbSet<MerchantSecurity> MerchantSecurities { get; }
        DbSet<Item> Items { get; }
        DbSet<Order> Orders { get; }
        DbSet<OrderItem> OrderItems { get; }
        DbSet<Invoice> Invoices { get; }

        Task<int> SaveChangesAsync(CancellationToken ct = default);
    }
}