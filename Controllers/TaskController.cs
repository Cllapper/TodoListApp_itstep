using Microsoft.AspNetCore.Mvc;
using System.Text;
using TodoListApp.Data;
using TodoListApp.Models;

namespace TodoListApp.Controllers
{
    public class TaskController : Controller
    {
        public IActionResult Index(string keyword, string status, string sort)
        {
            var tasks = TaskData.Tasks.AsQueryable();

            if (!tasks.Any())
            {
                return Content("Нет задач для отображения.");
            }

            if (!string.IsNullOrEmpty(keyword))
            {
                tasks = tasks.Where(t =>
                    (t.Title != null && t.Title.Contains(keyword, StringComparison.OrdinalIgnoreCase)) ||
                    (t.Description != null && t.Description.Contains(keyword, StringComparison.OrdinalIgnoreCase)));
            }

            if (!string.IsNullOrEmpty(status))
            {
                if (status.Equals("completed", StringComparison.OrdinalIgnoreCase))
                {
                    tasks = tasks.Where(t => t.IsCompleted);
                }
                else if (status.Equals("pending", StringComparison.OrdinalIgnoreCase))
                {
                    tasks = tasks.Where(t => !t.IsCompleted);
                }
            }

            ViewData["CurrentSort"] = sort;
            tasks = sort switch
            {
                "desc" => tasks.OrderByDescending(t => t.CreatedAt),
                _ => tasks.OrderBy(t => t.CreatedAt),
            };

            return View(tasks.ToList());
        }

        public IActionResult Details(int id)
        {
            var task = TaskData.Tasks.FirstOrDefault(t => t.Id == id);
            if (task == null)
            {
                return NotFound();
            }
            return View(task);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("Title,Description")] TaskModel task)
        {
            if (ModelState.IsValid)
            {
                task.Id = TaskData.Tasks.Any() ? TaskData.Tasks.Max(t => t.Id) + 1 : 1;
                task.IsCompleted = false;
                task.CreatedAt = DateTime.Now;
                TaskData.Tasks.Add(task);
                return RedirectToAction(nameof(Index));
            }

            return View(task);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Complete(int id)
        {
            var task = TaskData.Tasks.FirstOrDefault(t => t.Id == id);
            if (task == null)
            {
                return NotFound();
            }
            task.IsCompleted = true;
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var task = TaskData.Tasks.FirstOrDefault(t => t.Id == id);
            if (task != null)
            {
                TaskData.Tasks.Remove(task);
            }
            else
            {
                return NotFound();
            }
            return RedirectToAction(nameof(Index));
        }

        public JsonResult GetTasksJson()
        {
            return Json(TaskData.Tasks);
        }

        public IActionResult DownloadTasks()
        {
            var sb = new StringBuilder();
            sb.AppendLine("ID,Title,Description,IsCompleted,CreatedAt");

            foreach (var task in TaskData.Tasks)
            {
                sb.AppendLine($"{task.Id},\"{task.Title}\",\"{task.Description}\",{task.IsCompleted},{task.CreatedAt:yyyy-MM-dd HH:mm:ss}");
            }

            byte[] fileBytes = Encoding.UTF8.GetBytes(sb.ToString());
            return File(fileBytes, "text/csv", "tasks.csv");
        }
    }
}
