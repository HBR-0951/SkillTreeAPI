using Microsoft.EntityFrameworkCore;
using SkillTreeAPI.Core.Models;
using SkillTreeAPI.Core.Repositories.DbContexts;

namespace SkillTreeAPI.Core.Repositories;

public class SkillTreeRepo : ISkillTreeRepo
{
    private readonly SkillTreeDbContext _db;
    private readonly ILogger<SkillTreeRepo> _logger;

    public SkillTreeRepo(SkillTreeDbContext db, ILogger<SkillTreeRepo> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<List<Skill>> GetSkillsAsync()
    {
        return await _db.Skills.AsNoTracking().ToListAsync();
    }

    public async Task<Skill?> GetSkillBySlugAsync(string slug)
    {
        return await _db.Skills.AsNoTracking().FirstOrDefaultAsync(s => s.Slug == slug);
    }

    public async Task<bool> SkillsIfEmptyAsync(IEnumerable<Skill> seedSkills)
    {
        if (await _db.Skills.AnyAsync())
        {
            return false;
        }

        var skills = seedSkills as ICollection<Skill> ?? seedSkills.ToList();
        _db.Skills.AddRange(skills);
        await _db.SaveChangesAsync();
        _logger.LogInformation("Seeded {Count} skills into an empty Skills table", skills.Count);
        return true;
    }

    public async Task<List<Note>> GetNotesBySkillAsync(string skillSlug)
    {
        return await _db.Notes.AsNoTracking()
            .Where(n => n.SkillSlug == skillSlug)
            .OrderBy(n => n.Date)
            .ToListAsync();
    }

    public async Task<Note?> GetNoteBySlugAsync(string slug)
    {
        return await _db.Notes.AsNoTracking().FirstOrDefaultAsync(n => n.Slug == slug);
    }

    public async Task<bool> NotesIfEmptyAsync(IEnumerable<Note> seedNotes)
    {
        if (await _db.Notes.AnyAsync())
        {
            return false;
        }

        var notes = seedNotes as ICollection<Note> ?? seedNotes.ToList();
        _db.Notes.AddRange(notes);
        await _db.SaveChangesAsync();
        _logger.LogInformation("Seeded {Count} notes into an empty Notes table", notes.Count);
        return true;
    }
}