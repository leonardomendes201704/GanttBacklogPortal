using System.Text.Json;
using GanttBacklogPortal.Web.Models;

namespace GanttBacklogPortal.Web.Services;

public sealed class JsonProjectService : IProjectService
{
    private readonly IWebHostEnvironment _environment;
    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public JsonProjectService(IWebHostEnvironment environment)
    {
        _environment = environment;
    }

    public ProjectData GetCurrentProject()
    {
        var path = Path.Combine(_environment.ContentRootPath, "Data", "project-data.json");
        using var stream = File.OpenRead(path);

        return JsonSerializer.Deserialize<ProjectData>(stream, _jsonOptions)
            ?? new ProjectData();
    }

    public IReadOnlyList<Project> GetProjects()
    {
        return [GetCurrentProject().Project];
    }
}
