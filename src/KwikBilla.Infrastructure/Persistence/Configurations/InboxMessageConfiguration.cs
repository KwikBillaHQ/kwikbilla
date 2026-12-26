using KwikBilla.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KwikBilla.Infrastructure.Persistence.Configurations
{
    public class InboxMessageConfiguration : IEntityTypeConfiguration<InboxMessage>
    {
        public void Configure(EntityTypeBuilder<InboxMessage> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).ValueGeneratedNever();

            builder.Property(a => a.Payload)
                .IsRequired();

            builder.Property(a => a.Source)
                .HasConversion<string>()
                .IsRequired()
                .HasMaxLength(30);

            builder.HasIndex(x => x.CreatedAt)
                .HasFilter("\"ProcessedAt\" IS NULL");
        }
    }
}