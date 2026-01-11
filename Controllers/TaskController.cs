using Microsoft.AspNetCore.Mvc;
using TaskManagerMVC.Models;

namespace TaskManagerMVC.Controllers
{
    public class TaskController : Controller
    {
        // Temporary storage for tasks (front-end only)
        private static List<TaskModel> tasks = new List<TaskModel>
        {
            new TaskModel { Id = 1, Description = "Complete homework", Priority = "High", CreatedAt = DateTime.Now.AddHours(-2), IsCompleted = false },
            new TaskModel { Id = 2, Description = "Buy groceries", Priority = "Normal", CreatedAt = DateTime.Now.AddHours(-1), IsCompleted = false },
            new TaskModel { Id = 3, Description = "Read a book", Priority = "Low", CreatedAt = DateTime.Now, IsCompleted = true }
        };

        // GET: Task/Index - Display all tasks
        public IActionResult Index()
        {
            return View(tasks);
        }

        // GET: Task/Create - Show create form
        public IActionResult Create()
        {
            return View();
        }

        // POST: Task/Create - Handle form submission (front-end simulation)
        [HttpPost]
        public IActionResult Create(TaskModel task)
        {
            if (ModelState.IsValid)
            {
                task.Id = tasks.Count > 0 ? tasks.Max(t => t.Id) + 1 : 1;
                task.CreatedAt = DateTime.Now;
                task.IsCompleted = false;
                tasks.Add(task);
                return RedirectToAction("Index");
            }
            return View(task);
        }

        // GET: Task/Complete/5 - Mark task as complete
        public IActionResult Complete(int id)
        {
            var task = tasks.FirstOrDefault(t => t.Id == id);
            if (task != null)
            {
                task.IsCompleted = true;
            }
            return RedirectToAction("Index");
        }

        // GET: Task/Delete/5 - Delete a task
        public IActionResult Delete(int id)
        {
            var task = tasks.FirstOrDefault(t => t.Id == id);
            if (task != null)
            {
                tasks.Remove(task);
            }
            return RedirectToAction("Index");
        }
    }
}