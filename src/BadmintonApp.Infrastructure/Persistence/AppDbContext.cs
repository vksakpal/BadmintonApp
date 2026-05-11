using BadmintonApp.Domain.Aggregates.Awards;
using BadmintonApp.Domain.Aggregates.Events;
using BadmintonApp.Domain.Aggregates.Groups;
using BadmintonApp.Domain.Aggregates.Matches;
using BadmintonApp.Domain.Aggregates.Users;
using BadmintonApp.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BadmintonApp.Infrastructure.Persistence;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options)
    : IdentityDbContext<AppUser, IdentityRole<Guid>, Guid>(options)
{
    public DbSet<User> BadmintonUsers => Set<User>();
    public DbSet<Group> Groups => Set<Group>();
    public DbSet<GroupMember> GroupMembers => Set<GroupMember>();
    public DbSet<BadmintonEvent> BadmintonEvents => Set<BadmintonEvent>();
    public DbSet<Participant> Participants => Set<Participant>();
    public DbSet<Match> Matches => Set<Match>();
    public DbSet<MatchTeam> MatchTeams => Set<MatchTeam>();
    public DbSet<MatchSet> MatchSets => Set<MatchSet>();
    public DbSet<PlayerAward> PlayerAwards => Set<PlayerAward>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
