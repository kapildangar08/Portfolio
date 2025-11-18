using Portfolio.Api.Models;

namespace Portfolio.Api.Services;

public class SkillService : ISkillService
{
    private readonly List<SkillCategory> _skills;

    public SkillService()
    {
        _skills = new List<SkillCategory>
        {
            new SkillCategory("Frontend", new[]
            {
                "React / Next.js",
                "TypeScript",
                "Tailwind / Styled Components",
                "Accessibility & UX best practices"
            }),
            new SkillCategory("Backend", new[]
            {
                "Node.js / Express",
                "Python / Django",
                "REST & GraphQL APIs",
                "SQL & NoSQL databases"
            }),
            new SkillCategory("DevOps & Tools", new[]
            {
                "AWS & Netlify",
                "Docker & CI/CD",
                "Testing (Jest, Cypress)",
                "Agile & Scrum workflows"
            }),
            new SkillCategory("Soft Skills", new[]
            {
                "Product thinking",
                "Technical leadership",
                "Clear communication",
                "Continuous learning"
            })
        };
    }

    public IEnumerable<SkillCategory> GetAllSkills()
    {
        return _skills;
    }
}




