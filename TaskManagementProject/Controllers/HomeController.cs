using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TaskManagementProject.Data;
using TaskManagementProject.Models;
using System.Linq;

namespace TaskManagementProject.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly AppDbContext _context;

        // Hem Logger'ý hem de veritabaný baðlamýný (DbContext) buraya entegre ettik
        public HomeController(ILogger<HomeController> logger, AppDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        // ana sayfa
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        // hata sayfasýný cachelemedik hata düzeltildiði an silinir
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        // blog sayfasý
        public IActionResult Blog()
        {
            return View();
        }

        // sýkça sorulan sorular
        public IActionResult Faq()
        {
            return View();
        }
    }
}