using SkillTreeAPI.Core.Services;

namespace SkillTreeAPI.Models.Responses;

public record NoteHeadingResponse(string Id, string Text, int Level)
{
    public static NoteHeadingResponse FromHeading(MarkdownHeading heading) =>
        new(heading.Id, heading.Text, heading.Level);
}
