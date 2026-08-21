namespace SkillTreeAPI.Core.Services;

public record MarkdownHeading(string Id, string Text, int Level);

public record MarkdownRenderResult(string Html, List<MarkdownHeading> Headings);

public interface IMarkdownService
{
    MarkdownRenderResult Render(string markdown);
}
