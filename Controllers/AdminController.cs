using Microsoft.AspNetCore.Mvc;
using OnlineProductCatelog.Data;

namespace OnlineProductCatelog.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            var admin = _context.Admins.FirstOrDefault(a => a.Username == username && a.Password == password);
            if (admin != null)
            {
                HttpContext.Session.SetString("admin", admin.Username);
                return RedirectToAction("Dashboard", "Product");
            }
            ViewBag.Message = "Invalid credentials.";
            return View();
        }
    }
}
