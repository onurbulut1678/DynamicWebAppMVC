using System.Linq;
using DynamicWebAppMVC.Data;
using DynamicWebAppMVC.Models;
using Microsoft.AspNetCore.Http;   // Session extension'lar için
using Microsoft.AspNetCore.Mvc;

namespace DynamicWebAppMVC.Controllers
{
    public class TodoController : Controller
    {
        private readonly AppDbContext _context;
        public TodoController(AppDbContext context) => _context = context;

        // Oturumdaki kullanıcı
        private int? CurrentUserId => HttpContext.Session.GetInt32("UserId");

        [HttpGet]
        public IActionResult Index()
        {
            if (CurrentUserId is null) return RedirectToAction("Login", "Account");

            var items = _context.TodoItems
                                .Where(t => t.UserId == CurrentUserId)
                                .OrderByDescending(t => t.CreatedAt)
                                .ToList();

            ViewBag.Username = HttpContext.Session.GetString("Username");
            return View(items);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(string title)
        {
            if (CurrentUserId is null) return RedirectToAction("Login", "Account");

            if (string.IsNullOrWhiteSpace(title))
            {
                TempData["TodoError"] = "Görev başlığı boş olamaz.";
                return RedirectToAction("Index");
            }

            var item = new TodoItem
            {
                Title = title.Trim(),
                UserId = CurrentUserId.Value
            };

            _context.TodoItems.Add(item);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}
