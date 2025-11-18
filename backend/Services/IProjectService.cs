using Portfolio.Api.Models;

namespace Portfolio.Api.Services;

public interface IProjectService
{
    IEnumerable<Project> GetAllProjects();
    Project? GetProjectByTitle(string title);
}




