using GanttBacklogPortal.Web.Models;

namespace GanttBacklogPortal.Web.Services;

public interface IProjectService
{
    ProjectData GetCurrentProject();

    IReadOnlyList<Project> GetProjects();
}
