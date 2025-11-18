using Portfolio.Api.Models;

namespace Portfolio.Api.Services;

public class ProjectService : IProjectService
{
    private readonly List<Project> _projects;

    public ProjectService()
    {
        _projects = new List<Project>
        {
            new Project(
                "Insight Dashboard",
                "Comprehensive analytics platform driving data-informed decisions with real-time visualizations and automated reporting.",
                "https://images.unsplash.com/photo-1509391366360-2e959784a276?auto=format&fit=crop&w=900&q=80",
                "Analytics dashboard",
                new[] { "React", "TypeScript", "Node.js" },
                new[]
                {
                    new ProjectLink("Live Demo", "#", "bi bi-box-arrow-up-right"),
                    new ProjectLink("GitHub", "#", "bi bi-github")
                }),
            new Project(
                "Commerce Engine",
                "Scalable e-commerce platform featuring personalized product recommendations and seamless payments.",
                "https://images.unsplash.com/photo-1509391366360-2e959784a276?auto=format&fit=crop&w=900&q=80",
                "E-commerce experience",
                new[] { "Next.js", "GraphQL", "AWS" },
                new[]
                {
                    new ProjectLink("Case Study", "#", "bi bi-file-earmark-text"),
                    new ProjectLink("GitHub", "#", "bi bi-github")
                }),
            new Project(
                "Focus Flow",
                "Productivity suite for high-performing teams, delivering realtime collaboration and intelligent task automation.",
                "https://images.unsplash.com/photo-1517430816045-df4b7de11d1d?auto=format&fit=crop&w=900&q=80",
                "Mobile productivity app",
                new[] { "React Native", "Firebase", "Figma" },
                new[]
                {
                    new ProjectLink("Live Demo", "#", "bi bi-box-arrow-up-right"),
                    new ProjectLink("GitHub", "#", "bi bi-github")
                })
        };
    }

    public IEnumerable<Project> GetAllProjects()
    {
        return _projects;
    }

    public Project? GetProjectByTitle(string title)
    {
        return _projects.FirstOrDefault(p => 
            p.Title.Equals(title, StringComparison.OrdinalIgnoreCase));
    }
}




