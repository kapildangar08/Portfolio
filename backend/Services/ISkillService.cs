using Portfolio.Api.Models;

namespace Portfolio.Api.Services;

public interface ISkillService
{
    IEnumerable<SkillCategory> GetAllSkills();
}




