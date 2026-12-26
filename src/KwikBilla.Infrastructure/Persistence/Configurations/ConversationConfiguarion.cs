using KwikBilla.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KwikBilla.Infrastructure.Persistence.Configurations
{
    public class ConversationConfiguarion : IEntityTypeConfiguration<Conversation>
    {
        public void Configure(EntityTypeBuilder<Conversation> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).ValueGeneratedNever();

            builder.Property(a => a.PhoneNumber)
                .IsRequired();

            builder.Property(a => a.Type)
                .HasConversion<string>()
                .IsRequired()
                .HasMaxLength(30);

            builder.HasIndex(x => x.PhoneNumber)
                .HasFilter("\"EndedAt\" IS NULL");
        }
    }
}