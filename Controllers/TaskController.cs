using Microsoft.AspNetCore.Mvc;
using ToDoList.Models;

namespace ToDoListApp.Controllers
{
    public class TaskController : Controller
    {
        // Static list to hold tasks in memory
        private static List<TaskModel> tasks = new List<TaskModel>();

        public IActionResult Index()
        {
            return View(tasks);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(TaskModel task)
        {
            if (!ModelState.IsValid)
            {
                return View(task);
            }

            task.Id = tasks.Count > 0 ? tasks.Max(t => t.Id) + 1 : 1;
            tasks.Add(task);

            return RedirectToAction("Index");
        }

        public IActionResult Complete(int id)
        {
            var task = tasks.FirstOrDefault(t => t.Id == id);
            if (task != null)
            {
                task.IsCompleted = !task.IsCompleted;
            }
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            tasks = tasks.Where(t => t.Id != id).ToList();
            return RedirectToAction("Index");
        }
    }
}
