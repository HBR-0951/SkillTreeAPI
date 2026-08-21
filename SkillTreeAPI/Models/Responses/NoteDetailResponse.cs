using SkillTreeAPI.Core.Models;
using SkillTreeAPI.Core.Services;

namespace SkillTreeAPI.Models.Responses;

public record NoteDetailResponse(
    string Slug,
    string Title,
    string Summary,
    DateOnly Date,
    List<string> Tags,
    string SkillSlug,
    string SkillName,
    string ContentHtml,
    List<NoteHeadingResponse> Headings,
    DateOnly? Updated,
    NoteRefResponse? Prev,
    NoteRefResponse? Next)
{
    public static NoteDetailResponse Build(Note note, string skillName, MarkdownRenderResult rendered, Note? prev, Note? next) =>
        new(
            note.Slug,
            note.Title,
            note.Summary,
            note.Date,
            note.Tags,
            note.SkillSlug,
            skillName,
            rendered.Html,
            rendered.Headings.Select(NoteHeadingResponse.FromHeading).ToList(),
            note.Updated,
            prev is null ? null : NoteRefResponse.FromNote(prev),
            next is null ? null : NoteRefResponse.FromNote(next));
}
