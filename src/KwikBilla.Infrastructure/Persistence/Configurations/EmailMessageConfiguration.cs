using KwikBilla.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KwikBilla.Infrastructure.Persistence.Configurations
{
    public class EmailMessageConfiguration : IEntityTypeConfiguration<EmailMessage>
    {
        public void Configure(EntityTypeBuilder<EmailMessage> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).ValueGeneratedNever();
            builder.Property(x => x.To).HasMaxLength(256).IsRequired();
            builder.Property(x => x.Subject).HasMaxLength(200).IsRequired();
            builder.Property(x => x.Body).IsRequired();

            builder.HasIndex(x => new { x.SentAt, x.NextAttemptAt });

            builder.HasMany(x => x.Attachments)
                .WithOne()
                .HasForeignKey(x => x.EmailId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}