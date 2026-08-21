using Microsoft.EntityFrameworkCore;
using SkillTreeAPI.Core.Models;

namespace SkillTreeAPI.Core.Repositories.DbContexts;

public class SkillTreeDbContext(DbContextOptions<SkillTreeDbContext> options) : DbContext(options)
{
    public DbSet<Skill> Skills => Set<Skill>();
    public DbSet<Note> Notes => Set<Note>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Note>(entity =>
        {
            entity.HasKey(n => n.Id);
            entity.HasIndex(n => n.Slug).IsUnique();
            entity.Property(n => n.Slug);
            entity.Property(n => n.SkillSlug);
            entity.Property(n => n.Title);
            entity.Property(n => n.Summary);
            entity.Property(n => n.Date);
            entity.Property(n => n.Updated);
            entity.Property(n => n.ContentMarkdown);
            entity.PrimitiveCollection(n => n.Tags);
        });

        modelBuilder.Entity<Skill>(entity =>
        {
            entity.HasKey(s => s.Id);
            entity.HasIndex(s => s.Slug).IsUnique();
            entity.Property(s => s.Slug);
            entity.Property(s => s.Name);
            entity.Property(s => s.Tier);
            entity.Property(s => s.Parent);
            entity.Property(s => s.Number);
            entity.Property(s => s.Progress);
            entity.Property(s => s.Blurb);
            entity.Property(s => s.NotesDir);
            entity.Property(s => s.NoteCount);
            entity.PrimitiveCollection(s => s.Tags);

            entity.OwnsOne(s => s.Position, position =>
            {
                position.Property(p => p.X);
                position.Property(p => p.Y);
            });

            entity.OwnsOne(s => s.Pending, pending =>
            {
                pending.Property(p => p.PrNumber);
                pending.Property(p => p.PrUrl);
            });

            entity.OwnsMany(s => s.Works, works =>
            {
                works.WithOwner().HasForeignKey("SkillId");
                works.Property<int>("Id");
                works.HasKey("Id");
                works.Property(w => w.Title);
                works.Property(w => w.Description);
                works.Property(w => w.Kind);
                works.Property(w => w.Stack);
                works.Property(w => w.Url);
            });
        });
    }
}
