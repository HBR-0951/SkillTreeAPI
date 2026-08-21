using Microsoft.AspNetCore.Mvc;
using SkillTreeAPI.Core.Models;
using SkillTreeAPI.Core.Repositories;
using SkillTreeAPI.Models.Responses;

namespace SkillTreeAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SkillsController : ControllerBase
{
    private readonly ISkillTreeRepo _repo;
    private readonly IHostEnvironment _env;

    public SkillsController(ISkillTreeRepo repo, IHostEnvironment env)
    {
        _repo = repo;
        _env = env;
    }

    [HttpGet]
    public async Task<IEnumerable<Skill>> GetSkills()
    {
        return await _repo.GetSkillsAsync();
    }

    [HttpGet("{slug}/notes")]
    public async Task<ActionResult<IEnumerable<NoteSummaryResponse>>> GetSkillNotes(string slug)
    {
        var skill = await _repo.GetSkillBySlugAsync(slug);
        if (skill is null)
        {
            return NotFound();
        }

        var notes = await _repo.GetNotesBySkillAsync(slug);
        return Ok(notes.Select(NoteSummaryResponse.FromNote));
    }

    [HttpPost("mgmt/mockData")]
    public async Task<IActionResult> SkillsMockData()
    {
        if (!_env.IsDevelopment())
        {
            return NotFound();
        }

        var seeded = await _repo.SkillsIfEmptyAsync(Core.Repositories.MockData.SkillsMockData.All);
        return Ok(seeded
            ? $"Seeded {Core.Repositories.MockData.SkillsMockData.All.Count} skills."
            : "Skills table already has data, skipped.");
    }
}
