using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskManagementProject.Data;
using TaskManagementProject.Models;
using System.Linq;

namespace TaskManagementProject.Controllers
{
    public class TodoTaskController : Controller
    {
        private readonly AppDbContext _context;

        public TodoTaskController(AppDbContext context)
        {
            _context = context;
        }

        // görevleri listeleme
        public IActionResult Index()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var tasks = _context.TodoTasks
                .Include(t => t.Category)
                .Where(t => t.UserId == userId)
                .ToList();

            return View(tasks);
        }

        // yeni görev ekleme sayfası
        [HttpGet]
        public IActionResult Create()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            ViewBag.Categories = _context.Categories.ToList();
            return View();
        }

        // yeni görev ekleme işlemi
        [HttpPost]
        public IActionResult Create(TodoTask task)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            // Kullanıcı ID'sini arkada set ediyoruz
            task.UserId = userId.Value;

            // Formdan gelen Title, Description, CategoryId, Status ve Deadline verilerini 
            //hiçbir filtreye takılmadan doğrudan veritabanına yazıyoruz.
            if (!string.IsNullOrEmpty(task.Title))
            {
                _context.TodoTasks.Add(task);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.Categories = _context.Categories.ToList();
            return View(task);
        }

        // görev silme işlemi
        public IActionResult Delete(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            var task = _context.TodoTasks.FirstOrDefault(t => t.Id == id && t.UserId == userId);
            if (task != null)
            {
                _context.TodoTasks.Remove(task);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        // görev durumunu tıklayınca değiştiren metot
        public IActionResult ToggleStatus(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            var task = _context.TodoTasks.FirstOrDefault(t => t.Id == id && t.UserId == userId);
            if (task != null)
            {
                // Sırayla durumları döngüye sokuyoruz
                if (task.Status == "Başlanmadı") task.Status = "Devam Ediyor";
                else if (task.Status == "Devam Ediyor") task.Status = "Tamamlandı";
                else task.Status = "Başlanmadı";

                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
        // görev düzenleme sayfası
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            var task = _context.TodoTasks.FirstOrDefault(t => t.Id == id && t.UserId == userId);
            if (task == null) return RedirectToAction("Index");

            ViewBag.Categories = _context.Categories.ToList();
            return View(task);
        }

        // görev düzenleme işlemi
        [HttpPost]
        public IActionResult Edit(TodoTask task)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            var existingTask = _context.TodoTasks.FirstOrDefault(t => t.Id == task.Id && t.UserId == userId);
            if (existingTask != null)
            {
                existingTask.Title = task.Title;
                existingTask.Description = task.Description;
                existingTask.CategoryId = task.CategoryId;
                existingTask.Status = task.Status;
                existingTask.Deadline = task.Deadline;

                _context.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.Categories = _context.Categories.ToList();
            return View(task);
        }
    }
}