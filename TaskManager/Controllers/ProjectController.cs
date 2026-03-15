using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic; 
using TaskManager.Models;

namespace TaskManager.Controllers;

public class ProjectController : Controller
{
    static List<Project> projects = new();

    public IActionResult Index()
    {
        return View(projects);
    }

    public IActionResult create()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Create(Project project)
    {
        projects.Add(project);
        return RedirectToAction("Index");
    }
}