namespace SkillTreeAPI.Core.Models;

public class Note
{
    private Note(
        long id,
        string slug,
        string skillSlug,
        string title,
        string summary,
        DateOnly date,
        DateOnly? updated,
        List<string> tags,
        string contentMarkdown)
    {
        Id = id;
        Slug = slug;
        SkillSlug = skillSlug;
        Title = title;
        Summary = summary;
        Date = date;
        Updated = updated;
        Tags = tags;
        ContentMarkdown = contentMarkdown;
    }

    public Note(
        string slug,
        string skillSlug,
        string title,
        string summary,
        DateOnly date,
        DateOnly? updated,
        List<string> tags,
        string contentMarkdown)
        : this(0, slug, skillSlug, title, summary, date, updated, tags, contentMarkdown)
    {
    }

    public long Id { get; }
    public string Slug { get; }

    /// <summary>軟參照到 Skill.Slug，跟 Skill.Parent 一樣不是真的 EF FK。</summary>
    public string SkillSlug { get; }
    public string Title { get; }
    public string Summary { get; }
    public DateOnly Date { get; }
    public DateOnly? Updated { get; }
    public List<string> Tags { get; }
    public string ContentMarkdown { get; }
}
