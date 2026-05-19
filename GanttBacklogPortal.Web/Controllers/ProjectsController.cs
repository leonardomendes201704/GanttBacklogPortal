using GanttBacklogPortal.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace GanttBacklogPortal.Web.Controllers;

[Route("projects")]
public sealed class ProjectsController : Controller
{
    private readonly IProjectService _projectService;

    public ProjectsController(IProjectService projectService)
    {
        _projectService = projectService;
    }

    [HttpGet("")]
    public IActionResult Index()
    {
        return Json(_projectService.GetProjects());
    }

    [HttpGet("current")]
    public IActionResult Current()
    {
        return Json(_projectService.GetCurrentProject());
    }
}
