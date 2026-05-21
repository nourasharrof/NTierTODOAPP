using Microsoft.AspNetCore.Mvc;
using NTierTodoApp.Models;
using System.Diagnostics;


namespace NTierTodoApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly ITaskService _taskService;

        public HomeController(ITaskService taskService)
        {
            _taskService = taskService;
        }

        // ==============================
        // ⁄—÷ Ã„Ì⁄ «·„Â«„
        // ==============================
        public IActionResult Index()
        {
            var tasks = _taskService.GetAllTasks();
            return View(tasks);
        }

        // ==============================
        // ≈÷«›… „Â„… ÃœÌœ… (POST)
        // ==============================
        [HttpPost]
        public IActionResult AddTask(string title)
        {
            _taskService.AddTask(title);
            return RedirectToAction("Index");
        }

        // ==============================
        // ≈ „«„ „Â„… (POST)
        // ==============================
        [HttpPost]
        public IActionResult CompleteTask(int id)
        {
            _taskService.CompleteTask(id);
            return RedirectToAction("Index");
        }

        // ==============================
        // Õ–› „Â„… (POST) - Delete Task Feature
        // ==============================
        [HttpPost]
        public IActionResult DeleteTask(int id)
        {
            _taskService.DeleteTask(id);
            return RedirectToAction("Index");
        }
    }
}
