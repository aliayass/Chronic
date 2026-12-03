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
    public DbSet<Tag> Tags => Set<Tag>();
    public DbSet<DictionaryTerm> DictionaryTerms => Set<DictionaryTerm>();
    public DbSet<BlogPost> BlogPosts => Set<BlogPost>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        
        // Konfigürasyonlar
        builder.Entity<TaskItem>()
            .HasOne(t => t.Project)
            .WithMany(p => p.Tasks)
            .HasForeignKey(t => t.ProjectId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<BlogPost>(b =>
        {
            // Silinmemiş yazılar arasında slug benzersiz (silinen yazının slug'ı tekrar kullanılabilir).
            b.HasIndex(p => p.Slug)
                .IsUnique()
                .HasFilter("\"IsDeleted\" = false");
            b.HasIndex(p => new { p.IsPublished, p.PublishedAt });
        });
    }
}
