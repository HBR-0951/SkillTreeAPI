using SkillTreeAPI.Core.Models;

namespace SkillTreeAPI.Core.Repositories;

public interface ISkillTreeRepo
{
    Task<List<Skill>> GetSkillsAsync();

    Task<Skill?> GetSkillBySlugAsync(string slug);

    Task<bool> SkillsIfEmptyAsync(IEnumerable<Skill> seedSkills);

    Task<List<Note>> GetNotesBySkillAsync(string skillSlug);

    Task<Note?> GetNoteBySlugAsync(string slug);

    /// <summary>只有在 Notes 表是空的時候才會 insert；回傳是否真的有 seed。</summary>
    Task<bool> NotesIfEmptyAsync(IEnumerable<Note> seedNotes);
}
