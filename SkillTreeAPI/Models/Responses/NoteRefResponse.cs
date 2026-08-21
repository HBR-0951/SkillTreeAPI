using SkillTreeAPI.Core.Models;

namespace SkillTreeAPI.Models.Responses;

public record NoteRefResponse(string Slug, string Title)
{
    public static NoteRefResponse FromNote(Note note) => new(note.Slug, note.Title);
}
