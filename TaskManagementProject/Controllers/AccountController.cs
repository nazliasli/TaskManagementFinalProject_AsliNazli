using Microsoft.AspNetCore.Mvc;
using TaskManagementProject.Data;
using TaskManagementProject.Models;
using System.Linq;

namespace TaskManagementProject.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;

        // Dependency Injection ile veritabanı köprümüzü Controller'a çağırıyoruz.
        public AccountController(AppDbContext context)
        {
            _context = context;
        }

        // kayıt olma sayfayı gösterme
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        // kaydı veritabanına kaydetme
        [HttpPost]
        public IActionResult Register(User user)
        {
            try
            {
                // Aynı e-posta adresiyle daha önce kayıt olunmuş mu kontrolü
                var existingUser = _context.Users.FirstOrDefault(u => u.Email == user.Email);
                if (existingUser != null)
                {
                    ViewBag.Error = "Bu e-posta adresi zaten kullanımda!";
                    return View(user);
                }

                // Kullanıcıyı doğrudan ekliyoruz
                _context.Users.Add(user);
                _context.SaveChanges();   // Veritabanına kaydet

                // kayıt başarılı ise kesin olarak Login sayfasına fırlatıyoruz
                return RedirectToAction("Login");
            }
            catch (System.Exception ex)
            {
                // Eğer SQL arka planda bir hata verirse ne hatası oldugu yazsın
              
                ViewBag.Error = "Veritabanı Hatası: " + ex.Message;
                return View(user);
            }
        }

        // giriş yapma sayfası
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // Oturum Açma işlemi
        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            // Veritabanında e-posta ve şifre eşleşiyor mu bakıyoruz
            var user = _context.Users.FirstOrDefault(u => u.Email == email && u.Password == password);

            if (user != null)
            {
            
                HttpContext.Session.SetInt32("UserId", user.Id);
                HttpContext.Session.SetString("UserFullName", user.FullName);
                HttpContext.Session.SetString("UserName", user.FullName);

                return RedirectToAction("Index", "TodoTask"); // Giriş yapınca Ana Sayfaya yolla
            }

            ViewBag.Error = "Hatalı e-posta veya şifre girdiniz!";
            return View();
        }

        // çıkış yapma işlemi
        public IActionResult Logout()
        {
            HttpContext.Session.Clear(); // Hafızadaki oturum bilgilerini temizle
            return RedirectToAction("Login");
        }
    }
}