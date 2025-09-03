using Microsoft.AspNetCore.Mvc;
using OnlineProductCatelog.Data;

namespace OnlineProductCatelog.Controllers
{
    public class CustomerController : Controller
    {
        private readonly ApplicationDbContext _context;
        public CustomerController(ApplicationDbContext context)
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
        public IActionResult Login(string Email, string Password)
        {
            var customer = _context.Customers.FirstOrDefault(c => c.Email == Email && c.Password == Password);
            if (customer != null)
            {
                HttpContext.Session.SetString("customer", customer.Email);
                string CustomerUser = HttpContext.Session.GetString("customer");
                TempData["CustomerUserMessage"] = CustomerUser;
                return RedirectToAction("Index", "Catalog");
            }
            ViewBag.Message = "Invalid login";
            return View();
        }
    }
}
