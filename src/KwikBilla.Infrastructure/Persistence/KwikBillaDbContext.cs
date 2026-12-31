using KwikBilla.Application.Abstractions;
using KwikBilla.Domain.Common;
using KwikBilla.Domain.Entities;
using KwikBilla.Infrastructure.Constants;
using KwikBilla.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace KwikBilla.Infrastructure.Persistence
{
    public class KwikBillaDbContext(DbContextOptions<KwikBillaDbContext> context)
        : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>(context), IAppDbContext
    {
        public DbSet<InboxMessage> InboxMessages => Set<InboxMessage>();
        public DbSet<Merchant> Merchants => Set<Merchant>();
        public DbSet<MerchantSettings> MerchantSettings => Set<MerchantSettings>();
        public DbSet<PayoutAccount> PayoutAccounts => Set<PayoutAccount>();
        public DbSet<ProcessedEvent> ProcessedEvents => Set<ProcessedEvent>();
        public DbSet<WhatsAppMessageStatus> WhatsAppMessageStatuses => Set<WhatsAppMessageStatus>();
        public DbSet<Conversation> Conversations => Set<Conversation>();
        public DbSet<OnboardingSession> OnboardingSessions => Set<OnboardingSession>();
        public DbSet<AccessToken> AccessTokens => Set<AccessToken>();
        public DbSet<EmailMessage> EmailMessages => Set<EmailMessage>();
        public DbSet<EmailAttachment> EmailAttachments => Set<EmailAttachment>();
        public DbSet<EmailVerification> EmailVerifications => Set<EmailVerification>();
        public DbSet<MerchantSecurity> MerchantSecurities => Set<MerchantSecurity>();
        public DbSet<Item> Items => Set<Item>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderItem> OrderItems => Set<OrderItem>();
        public DbSet<Invoice> Invoices => Set<Invoice>();

        public override Task<int> SaveChangesAsync(CancellationToken ct = default)
        {
            var now = DateTime.UtcNow;

            foreach (var entry in ChangeTracker.Entries<BaseEntity>())
            {
                if (entry.State == EntityState.Added)
                    entry.Entity.CreatedAt = now;
                else if (entry.State == EntityState.Modified)
                    entry.Entity.UpdatedAt = now;
            }

            return base.SaveChangesAsync(ct);
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.Entity<ApplicationUser>(entity =>
            {
                entity.HasIndex(x => new
                {
                    x.Email
                });

                entity.HasIndex(x => x.NormalizedEmail)
                    .IsUnique();
            });

            builder.HasDefaultSchema(DbSchemas.Main);
            builder.ApplyConfigurationsFromAssembly(typeof(KwikBillaDbContext).Assembly);

            base.OnModelCreating(builder);
        }
    }
}