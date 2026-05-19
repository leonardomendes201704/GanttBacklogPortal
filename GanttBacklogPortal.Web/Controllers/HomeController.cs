using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using GanttBacklogPortal.Web.Models;
using GanttBacklogPortal.Web.Services;

namespace GanttBacklogPortal.Web.Controllers;

public class HomeController : Controller
{
    private readonly IProjectService _projectService;

    public HomeController(IProjectService projectService)
    {
        _projectService = projectService;
    }

    public IActionResult Index()
    {
        return View(_projectService.GetCurrentProject());
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
