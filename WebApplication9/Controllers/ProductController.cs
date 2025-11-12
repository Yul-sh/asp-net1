using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication9.Models;

namespace WebApplication9.Controllers
{
    public class ProductController : Controller
    {
        private readonly AuthDbContext _context;

        public ProductController(AuthDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("UserLogin")))
            {
                TempData["Error"] = "Для доступа к каталогу необходимо войти в систему!";
                return RedirectToAction("SignIn", "Home");
            }

            var products = _context.Products.ToList();
            return View(products);
        }

        public IActionResult Details(int id)
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("UserLogin")))
            {
                TempData["Error"] = "Для доступа к деталям товара необходимо войти в систему!";
                return RedirectToAction("SignIn", "Home");
            }

            var product = _context.Products.FirstOrDefault(p => p.Id == id);
            
            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }
    }
}
