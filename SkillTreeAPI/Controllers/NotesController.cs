using Microsoft.AspNetCore.Mvc;
using SkillTreeAPI.Core.Repositories;
using SkillTreeAPI.Core.Repositories.MockData;
using SkillTreeAPI.Core.Services;
using SkillTreeAPI.Models.Responses;

namespace SkillTreeAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NotesController : ControllerBase
{
    private readonly ISkillTreeRepo _repo;
    private readonly IMarkdownService _markdownService;
    private readonly IHostEnvironment _env;

    public NotesController(
        ISkillTreeRepo repo,
        IMarkdownService markdownService,
        IHostEnvironment env)
    {
        _repo = repo;
        _markdownService = markdownService;
        _env = env;
    }

    [HttpGet("{slug}")]
    public async Task<ActionResult<NoteDetailResponse>> GetNote(string slug)
    {
        var note = await _repo.GetNoteBySlugAsync(slug);
        if (note is null)
        {
            return NotFound();
        }

        var skill = await _repo.GetSkillBySlugAsync(note.SkillSlug);
        var siblingNotes = await _repo.GetNotesBySkillAsync(note.SkillSlug);
        var index = siblingNotes.FindIndex(n => n.Slug == note.Slug);
        var prev = index > 0 ? siblingNotes[index - 1] : null;
        var next = index >= 0 && index < siblingNotes.Count - 1 ? siblingNotes[index + 1] : null;

        var rendered = _markdownService.Render(note.ContentMarkdown);

        return Ok(NoteDetailResponse.Build(note, skill?.Name ?? note.SkillSlug, rendered, prev, next));
    }

    [HttpPost("mgmt/mockData")]
    public async Task<IActionResult> NotesMockData()
    {
        if (!_env.IsDevelopment())
        {
            return NotFound();
        }

        var seeded = await _repo.NotesIfEmptyAsync(Core.Repositories.MockData.NotesMockData.All);
        return Ok(seeded
            ? $"Seeded {Core.Repositories.MockData.NotesMockData.All.Count} notes."
            : "Notes table already has data, skipped.");
    }
}
