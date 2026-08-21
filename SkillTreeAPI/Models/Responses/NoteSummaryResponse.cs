using SkillTreeAPI.Core.Models;

namespace SkillTreeAPI.Models.Responses;

public record NoteSummaryResponse(string Slug, string Title, string Summary, DateOnly Date, List<string> Tags)
{
    public static NoteSummaryResponse FromNote(Note note) =>
        new(note.Slug, note.Title, note.Summary, note.Date, note.Tags);
}
