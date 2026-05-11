using BadmintonApp.Domain.Aggregates.Matches;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BadmintonApp.Infrastructure.Persistence.Configurations;

public sealed class MatchSetConfiguration : IEntityTypeConfiguration<MatchSet>
{
    public void Configure(EntityTypeBuilder<MatchSet> builder)
    {
        builder.ToTable("MatchSets");
        builder.HasKey(s => s.Id);
        builder.OwnsOne(s => s.Score, score =>
        {
            score.Property(sc => sc.TeamA).HasColumnName("ScoreTeamA");
            score.Property(sc => sc.TeamB).HasColumnName("ScoreTeamB");
        });
    }
}
