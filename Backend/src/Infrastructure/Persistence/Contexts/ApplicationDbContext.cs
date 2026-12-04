using Chronic.Domain.Entities;
using Chronic.Persistence.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Chronic.Persistence.Contexts;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<Journal> Journals => Set<Journal>();
    public DbSet<Note> Notes => Set<Note>();
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<TaskItem> Tasks => Set<TaskItem>();
    public DbSet<DictionaryTerm> DictionaryTerms => Set<DictionaryTerm>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        
        // Konfigürasyonlar
        builder.Entity<TaskItem>()
            .HasOne(t => t.Project)
            .WithMany(p => p.Tasks)
            .HasForeignKey(t => t.ProjectId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Cascade);
        builder.Entity<TaskItem>().HasIndex(t => t.UserId);

        // Paylaşım anahtarı: benzersiz, herkese açık okumada bununla aranır (NULL'lar çakışmaz).
        builder.Entity<Note>().Property(n => n.ShareToken).HasMaxLength(64);
        builder.Entity<Note>().HasIndex(n => n.ShareToken).IsUnique();

        // Kullanıcı başına sözlük: liste sorgusu UserId'ye göre filtreler (null = ortak terim).
        builder.Entity<DictionaryTerm>().HasIndex(t => t.UserId);

        builder.Entity<RefreshToken>(b =>
        {
            b.ToTable("RefreshTokens");
            b.HasKey(t => t.Id);
            b.Property(t => t.UserId).IsRequired();
            b.Property(t => t.TokenHash).IsRequired().HasMaxLength(64);
            b.Property(t => t.ReplacedByTokenHash).HasMaxLength(64);
            b.Property(t => t.ClientType).IsRequired().HasMaxLength(16);
            b.Property(t => t.RevokedReason).HasMaxLength(32);
            b.Property(t => t.UserAgent).HasMaxLength(512);

            b.HasIndex(t => t.TokenHash).IsUnique();
            b.HasIndex(t => t.FamilyId);

            // Kullanıcı silinince oturumları da silinir.
            b.HasOne(t => t.User)
                .WithMany()
                .HasForeignKey(t => t.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
