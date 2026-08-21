using SkillTreeAPI.Core.Models;

namespace SkillTreeAPI.Core.Repositories;

public interface ISkillTreeRepo
{
    Task<List<Skill>> GetSkillsAsync();
    
    Task<bool> SkillsIfEmptyAsync(IEnumerable<Skill> seedSkills);
}
