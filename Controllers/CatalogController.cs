using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineProductCatelog.Data;
using OnlineProductCatelog.Models;
using System.Linq;

namespace OnlineProductCatelog.Controllers
{
    public class CatalogController : Controller
    {
        private readonly ApplicationDbContext _context;
        public CatalogController(ApplicationDbContext context)
        {
            _context = context;
        }
        
        public async Task<IActionResult> Index()
        {
            var products = await _context.Products.ToListAsync();
            return View(products);
        }

        public IActionResult AddToCart(int id)
        {
            var product = _context.Products.Find(id);
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("cart") ?? new List<CartItem>();

            var existing = cart.FirstOrDefault(c => c.Product.Id == id);
            if (existing != null) existing.Quantity++;
            else cart.Add(new CartItem { Product = product, Quantity = 1 });

            HttpContext.Session.SetObjectAsJson("cart", cart);
            UpdateProductStock(cart);
            return RedirectToAction("Index");
        }

        public IActionResult Cart()
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("cart") ?? new List<CartItem>();
            return View(cart);
        }

        public IActionResult Increase(int id)
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("cart");
            var item = cart.FirstOrDefault(c => c.Product.Id == id);
            if (item != null) item.Quantity++;
            HttpContext.Session.SetObjectAsJson("cart", cart);
            UpdateProductStock(cart);
            return RedirectToAction("Cart");
        }

        public IActionResult Decrease(int id)
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>("cart");
            var item = cart.FirstOrDefault(c => c.Product.Id == id);
            if (item != null && item.Quantity > 1) item.Quantity--;
            HttpContext.Session.SetObjectAsJson("cart", cart);
            DecreaseProductStock(cart);
            return RedirectToAction("Cart");
        }
        public void UpdateProductStock(List<CartItem> cart)
        {
            cart = cart.OrderByDescending(p=>p.Product.Id).ToList();

            foreach (var item in cart)
            {
               // (from p in _context.Products where p.Id == item.Product.Id select p).ToList().Select(i => i.Quantity = i.Quantity - 1);
                Product Product = _context.Products.Where(p => p.Id == item.Product.Id).FirstOrDefault();
                Product.Quantity = Product.Quantity - 1;
                _context.Products.Update(Product);
                _context.SaveChanges();
                break;
            }
        }

        public void DecreaseProductStock(List<CartItem> cart)
        {
            cart = cart.OrderByDescending(p => p.Product.Id).ToList();
            foreach (var item in cart)
            {
                //(from p in _context.Products where p.Id == item.Product.Id select p).ToList().ForEach(i => i.Quantity = i.Quantity + 1);
                Product Product = _context.Products.Where(p => p.Id == item.Product.Id).FirstOrDefault();
                Product.Quantity = Product.Quantity  +1;
                _context.Products.Update(Product);
                _context.SaveChanges();
            }
        }
    }
}
