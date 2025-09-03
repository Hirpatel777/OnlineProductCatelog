using Microsoft.AspNetCore.Mvc;
using OnlineProductCatelog.Data;
using OnlineProductCatelog.Models;

namespace OnlineProductCatelog.Controllers
{
    public class CheckoutController : Controller
    {
        public IActionResult Index()
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("cart") ?? new List<CartItem>();
            return View(cart);
        }

        [HttpPost]
        public IActionResult Pay()
        {
            HttpContext.Session.Remove("cart");
            return View("Success");
        }

        public IActionResult Success()
        {
            return View();
        }
    }
}
