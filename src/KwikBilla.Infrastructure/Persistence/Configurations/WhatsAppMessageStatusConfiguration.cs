using KwikBilla.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KwikBilla.Infrastructure.Persistence.Configurations
{
    public class WhatsAppMessageStatusConfiguration : IEntityTypeConfiguration<WhatsAppMessageStatus>
    {
        public void Configure(EntityTypeBuilder<WhatsAppMessageStatus> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.MessageId)
                .IsRequired()
                .HasMaxLength(255);

            builder.Property(x => x.Status)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(x => x.Timestamp)
                .IsRequired();

            builder.Property(x => x.RecipientId)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(x => x.ErrorTitle)
                .HasMaxLength(500);

            builder.Property(x => x.ErrorMessage)
                .HasMaxLength(1000);

            builder.Property(x => x.ErrorDetails)
                .HasMaxLength(2000);

            builder.Property(x => x.Href)
                .HasMaxLength(2000);

            builder.HasIndex(x => new
            {
                x.MessageId,
                x.Status
            })
            .IsUnique();

            builder.HasIndex(x => new
            {
                x.MessageId,
                x.CreatedAt
            });
        }
    }
}