using Ganss.Xss;
using Markdig;
using Markdig.Renderers;
using Markdig.Renderers.Html;
using Markdig.Syntax;

namespace SkillTreeAPI.Core.Services;

public class MarkdownService : IMarkdownService
{
    private readonly MarkdownPipeline _pipeline = new MarkdownPipelineBuilder()
        .UseAutoIdentifiers()
        .Build();

    private readonly HtmlSanitizer _sanitizer = new();

    private readonly HtmlSanitizer _plainTextSanitizer = CreatePlainTextSanitizer();

    private static HtmlSanitizer CreatePlainTextSanitizer()
    {
        var sanitizer = new HtmlSanitizer();
        sanitizer.AllowedTags.Clear();
        return sanitizer;
    }

    public MarkdownRenderResult Render(string markdown)
    {
        var document = Markdown.Parse(markdown, _pipeline);

        var html = _sanitizer.Sanitize(RenderToHtml(document));

        var headings = document
            .Descendants<HeadingBlock>()
            .Where(h => h.Level is 2 or 3)
            .Select(h => new MarkdownHeading(
                h.TryGetAttributes()?.Id ?? string.Empty,
                RenderInlineToPlainText(h.Inline),
                h.Level))
            .ToList();

        return new MarkdownRenderResult(html, headings);
    }

    private string RenderToHtml(MarkdownDocument document)
    {
        using var writer = new StringWriter();
        var renderer = new HtmlRenderer(writer);
        _pipeline.Setup(renderer);
        renderer.Render(document);
        return writer.ToString();
    }

    /// <summary>把標題裡的 inline markdown（粗體、連結等）轉成純文字，重用同一個 sanitizer 把 HTML tag 全部剝掉。</summary>
    private string RenderInlineToPlainText(Markdig.Syntax.Inlines.ContainerInline? inline)
    {
        if (inline is null)
        {
            return string.Empty;
        }

        using var writer = new StringWriter();
        var renderer = new HtmlRenderer(writer);
        _pipeline.Setup(renderer);
        renderer.Render(inline);

        return _plainTextSanitizer.Sanitize(writer.ToString()).Trim();
    }
}
