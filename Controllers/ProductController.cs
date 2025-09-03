using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineProductCatelog.Data;
using OnlineProductCatelog.Models;

namespace OnlineProductCatelog.Controllers
{
    public class ProductController : Controller
    {
        private readonly ApplicationDbContext _context;
        public ProductController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> Dashboard()
        {
            var products = await _context.Products.ToListAsync();
            return View(products);
        }
        // public IActionResult Dashboard() => View(_context.Products.ToList());

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        // [HttpGet]
        //public IActionResult Create() => View();

        [HttpPost]
        public async Task<IActionResult> Create(Product product, IFormFile image)
        {
            if (image != null)
            {
                var fileName = Path.GetFileName(image.FileName);
                var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images", fileName);
                using var stream = new FileStream(path, FileMode.Create);
                await image.CopyToAsync(stream);
                product.ImageUrl = fileName;
            }

            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return RedirectToAction("Dashboard");
        }

    }
}
