namespace Portfolio.Api.Models;

public record Project(
    string Title,
    string Description,
    string Image,
    string Alt,
    string[] Tags,
    ProjectLink[] Links);

public record ProjectLink(
    string Label,
    string Href,
    string Icon);




