using BadmintonApp.Domain.Aggregates.Matches;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BadmintonApp.Infrastructure.Persistence.Configurations;

public sealed class MatchConfiguration : IEntityTypeConfiguration<Match>
{
    public void Configure(EntityTypeBuilder<Match> builder)
    {
        builder.ToTable("Matches");
        builder.HasKey(m => m.Id);
        builder.HasMany(m => m.Teams)
            .WithOne()
            .HasForeignKey(t => t.MatchId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(m => m.Sets)
            .WithOne()
            .HasForeignKey(s => s.MatchId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.Ignore(m => m.DomainEvents);
    }
}
