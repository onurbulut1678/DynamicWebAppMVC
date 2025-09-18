using System.Linq;
using DynamicWebAppMVC.Data;
using DynamicWebAppMVC.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DynamicWebAppMVC.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;
        public AccountController(AppDbContext context) => _context = context;

        // GET: /Account/Register
        [HttpGet]
        public IActionResult Register() => View();

        // POST: /Account/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(User user)
        {
            if (!ModelState.IsValid) return View(user);

            bool exists = _context.Users.Any(u => u.Username == user.Username);
            if (exists)
            {
                ModelState.AddModelError("", "Bu kullanıcı adı zaten kayıtlı.");
                return View(user);
            }

            // DEMO: Şifre hash'lenmiyor
            _context.Users.Add(user);
            _context.SaveChanges();

            TempData["RegisterOk"] = "Kayıt başarılı! Giriş yapabilirsiniz.";
            return RedirectToAction("Login");
        }

        // GET: /Account/Login
        [HttpGet]
        public IActionResult Login()
        {
            ViewBag.RegisterOk = TempData["RegisterOk"];
            return View();
        }

        // POST: /Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(User form)
        {
            var user = _context.Users
                .FirstOrDefault(u => u.Username == form.Username && u.Password == form.Password);

            if (user is null)
            {
                ModelState.AddModelError("", "Kullanıcı adı veya şifre yanlış!");
                return View(form);
            }

            // 🔹 Session'a yaz
            HttpContext.Session.SetInt32("UserId", user.Id);
            HttpContext.Session.SetString("Username", user.Username);

            // 🔹 To-Do paneline yönlendir
            return RedirectToAction("Index", "Todo");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
