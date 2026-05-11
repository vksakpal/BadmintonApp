using BadmintonApp.Domain.Aggregates.Events;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BadmintonApp.Infrastructure.Persistence.Configurations;

public sealed class BadmintonEventConfiguration : IEntityTypeConfiguration<BadmintonEvent>
{
    public void Configure(EntityTypeBuilder<BadmintonEvent> builder)
    {
        builder.ToTable("BadmintonEvents");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Title).HasMaxLength(200).IsRequired();
        builder.Property(e => e.Location).HasMaxLength(300);
        builder.HasMany(e => e.Participants)
            .WithOne()
            .HasForeignKey(p => p.EventId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.Ignore(e => e.DomainEvents);
    }
}
