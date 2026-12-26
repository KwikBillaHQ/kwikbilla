using KwikBilla.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KwikBilla.Infrastructure.Persistence.Configurations
{
    public class OnboardingSessionConfiguration : IEntityTypeConfiguration<OnboardingSession>
    {
        public void Configure(EntityTypeBuilder<OnboardingSession> builder)
        {
            builder.Property(x => x.Id).ValueGeneratedNever();
            builder.Property(x => x.CurrentStep).HasConversion<string>().HasMaxLength(30).IsRequired();
            builder.HasOne<Conversation>()
                .WithOne()
                .HasForeignKey<OnboardingSession>(x => x.ConversationId);
        }
    }
}