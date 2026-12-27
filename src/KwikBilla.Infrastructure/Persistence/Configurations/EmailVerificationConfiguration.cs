using KwikBilla.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KwikBilla.Infrastructure.Persistence.Configurations
{
    public class EmailVerificationConfiguration : IEntityTypeConfiguration<EmailVerification>
    {
        public void Configure(EntityTypeBuilder<EmailVerification> builder)
        {
            builder.Property(x => x.Id).ValueGeneratedNever();
            builder.Property(x => x.Email).HasMaxLength(256).IsRequired();
            builder.Property(x => x.CodeHash).HasMaxLength(256).IsRequired();

            builder.HasOne<Conversation>()
                .WithOne()
                .HasForeignKey<EmailVerification>(x => x.ConversationId);
        }
    }
}
