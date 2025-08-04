using Microsoft.EntityFrameworkCore;
using GlobalAssassination.Core.Models;

namespace GlobalAssassination.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<GameSession> GameSessions { get; set; }
    public DbSet<Target> Targets { get; set; }
    public DbSet<Capture> Captures { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // User configuration
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Email).IsUnique();
            entity.HasIndex(e => e.Username).IsUnique();
            
            entity.Property(e => e.Email)
                .IsRequired()
                .HasMaxLength(256);
                
            entity.Property(e => e.Username)
                .IsRequired()
                .HasMaxLength(50);
                
            entity.Property(e => e.FirstName)
                .HasMaxLength(50);
                
            entity.Property(e => e.LastName)
                .HasMaxLength(50);
                
            entity.Property(e => e.Bio)
                .HasMaxLength(500);

            entity.Property(e => e.PasswordHash)
                .IsRequired();

            // Configure navigation properties explicitly
            entity.HasMany(e => e.AssignedTargets)
                .WithOne(t => t.Hunter)
                .HasForeignKey(t => t.HunterId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasMany(e => e.TargetedBy)
                .WithOne(t => t.Prey)
                .HasForeignKey(t => t.PreyId)
                .OnDelete(DeleteBehavior.Restrict);

            // Configure many-to-many relationship with GameSession
            entity.HasMany(e => e.GameSessions)
                .WithMany(gs => gs.Players)
                .UsingEntity(j => j.ToTable("GameSessionPlayers"));
        });

        // GameSession configuration
        modelBuilder.Entity<GameSession>(entity =>
        {
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(100);
                
            entity.Property(e => e.Description)
                .HasMaxLength(500);
                
            entity.HasOne(e => e.CreatedBy)
                .WithMany()
                .HasForeignKey(e => e.CreatedById)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Target configuration
        modelBuilder.Entity<Target>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.HasOne(e => e.GameSession)
                .WithMany(gs => gs.Targets)
                .HasForeignKey(e => e.GameSessionId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Capture configuration
        modelBuilder.Entity<Capture>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.HasOne(e => e.Hunter)
                .WithMany()
                .HasForeignKey(e => e.HunterId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Prey)
                .WithMany()
                .HasForeignKey(e => e.PreyId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Target)
                .WithMany()
                .HasForeignKey(e => e.TargetId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.GameSession)
                .WithMany(gs => gs.Captures)
                .HasForeignKey(e => e.GameSessionId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.VerifiedBy)
                .WithMany()
                .HasForeignKey(e => e.VerifiedById)
                .OnDelete(DeleteBehavior.SetNull);

            entity.Property(e => e.ImageUrl)
                .IsRequired()
                .HasMaxLength(500);
        });
    }
}
