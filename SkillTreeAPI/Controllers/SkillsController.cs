using Microsoft.AspNetCore.Mvc;
using SkillTreeAPI.Core.Models;
using SkillTreeAPI.Core.Repositories;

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
    
    [HttpPost("mockData")]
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
