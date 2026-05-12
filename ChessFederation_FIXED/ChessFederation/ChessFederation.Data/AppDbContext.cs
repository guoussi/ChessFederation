using ChessFederation.Core.Models;
using Microsoft.EntityFrameworkCore;
namespace ChessFederation.Data;
public class AppDbContext : DbContext
{
public DbSet<Player> Players => Set<Player>();
public DbSet<Competition> Competitions => Set<Competition>();
public DbSet<CompetitionRegistration> Registrations =>
Set<CompetitionRegistration>();
public DbSet<Round> Rounds => Set<Round>();
public DbSet<Game> Games => Set<Game>();
public DbSet<EloChange> EloChanges => Set<EloChange>();
public AppDbContext(DbContextOptions<AppDbContext> options) :
base(options) { }
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
modelBuilder.Entity<Player>(e =>
{
e.HasKey(p => p.Id);
e.Property(p => p.FirstName).IsRequired().HasMaxLength(100);
e.Property(p => p.LastName).IsRequired().HasMaxLength(100);
e.Property(p => p.Email).HasMaxLength(200);
});
modelBuilder.Entity<Competition>(e =>
{
e.HasKey(c => c.Id);
e.Property(c => c.Name).IsRequired().HasMaxLength(200);
});
modelBuilder.Entity<CompetitionRegistration>(e =>
{
e.HasKey(r => r.Id);
e.HasIndex(r => new { r.CompetitionId, r.PlayerId }).IsUnique();
e.HasOne(r => r.Competition)
.WithMany(c => c.Registrations)
.HasForeignKey(r => r.CompetitionId);
e.HasOne(r => r.Player)
.WithMany(p => p.Registrations)
.HasForeignKey(r => r.PlayerId);
});
modelBuilder.Entity<Round>(e =>
{
e.HasKey(r => r.Id);
e.HasOne(r => r.Competition)
.WithMany(c => c.Rounds)
.HasForeignKey(r => r.CompetitionId);
});
modelBuilder.Entity<Game>(e =>
{
e.HasKey(g => g.Id);
e.HasOne(g => g.Round)
.WithMany(r => r.Games)
.HasForeignKey(g => g.RoundId);
e.HasOne(g => g.WhitePlayer)
.WithMany(p => p.GamesAsWhite)
.HasForeignKey(g => g.WhitePlayerId)
.OnDelete(DeleteBehavior.Restrict);
e.HasOne(g => g.BlackPlayer)
.WithMany(p => p.GamesAsBlack)
.HasForeignKey(g => g.BlackPlayerId)
.OnDelete(DeleteBehavior.Restrict);
});
modelBuilder.Entity<EloChange>(e =>
{
e.HasKey(h => h.Id);
e.HasOne(h => h.Player)
.WithMany()
.HasForeignKey(h => h.PlayerId);
e.HasOne(h => h.Game)
.WithMany()
.HasForeignKey(h => h.GameId)
.OnDelete(DeleteBehavior.Cascade);
});
}
}
