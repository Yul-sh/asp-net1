using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using WebApplication9.Models;

namespace WebApplication9.Controllers
{
    public class CartController : Controller
    {
        private readonly AuthDbContext _context;

        public CartController(AuthDbContext context)
        {
            _context = context;
        }

        private List<CartItem> GetCart()
        {
            var cartJson = HttpContext.Session.GetString("Cart");
            if (string.IsNullOrEmpty(cartJson))
            {
                return new List<CartItem>();
            }
            return JsonSerializer.Deserialize<List<CartItem>>(cartJson) ?? new List<CartItem>();
        }

        private void SaveCart(List<CartItem> cart)
        {
            var cartJson = JsonSerializer.Serialize(cart);
            HttpContext.Session.SetString("Cart", cartJson);
        }

        private bool IsAuthorized()
        {
            return !string.IsNullOrEmpty(HttpContext.Session.GetString("UserLogin"));
        }

        public IActionResult Index()
        {
            if (!IsAuthorized())
            {
                TempData["Error"] = "Для доступа к корзине необходимо войти в систему!";
                return RedirectToAction("SignIn", "Home");
            }

            var cart = GetCart();
            ViewBag.Total = cart.Sum(item => item.Total);
            return View(cart);
        }

        [HttpPost]
        public IActionResult AddToCart(int productId, int quantity = 1)
        {
            if (!IsAuthorized())
            {
                TempData["Error"] = "Для добавления товара в корзину необходимо войти в систему!";
                return RedirectToAction("SignIn", "Home");
            }

            var product = _context.Products.FirstOrDefault(p => p.Id == productId);
            
            if (product == null)
            {
                TempData["Error"] = "Товар не найден!";
                return RedirectToAction("Index", "Product");
            }

            if (product.Stock < quantity)
            {
                TempData["Error"] = "Недостаточно товара на складе!";
                return RedirectToAction("Index", "Product");
            }

            var cart = GetCart();
            var existingItem = cart.FirstOrDefault(item => item.ProductId == productId);

            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
            }
            else
            {
                cart.Add(new CartItem
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    Price = product.Price,
                    Quantity = quantity
                });
            }

            SaveCart(cart);
            TempData["Message"] = $"Товар \"{product.Name}\" добавлен в корзину!";
            return RedirectToAction("Index", "Product");
        }

        [HttpPost]
        public IActionResult UpdateQuantity(int productId, int quantity)
        {
            if (!IsAuthorized())
            {
                TempData["Error"] = "Для изменения корзины необходимо войти в систему!";
                return RedirectToAction("SignIn", "Home");
            }

            if (quantity <= 0)
            {
                return RemoveFromCart(productId);
            }

            var cart = GetCart();
            var item = cart.FirstOrDefault(i => i.ProductId == productId);

            if (item != null)
            {
                var product = _context.Products.FirstOrDefault(p => p.Id == productId);
                if (product != null && product.Stock >= quantity)
                {
                    item.Quantity = quantity;
                    SaveCart(cart);
                }
                else
                {
                    TempData["Error"] = "Недостаточно товара на складе!";
                }
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult RemoveFromCart(int productId)
        {
            if (!IsAuthorized())
            {
                TempData["Error"] = "Для изменения корзины необходимо войти в систему!";
                return RedirectToAction("SignIn", "Home");
            }

            var cart = GetCart();
            var item = cart.FirstOrDefault(i => i.ProductId == productId);

            if (item != null)
            {
                cart.Remove(item);
                SaveCart(cart);
                TempData["Message"] = "Товар удален из корзины!";
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult ClearCart()
        {
            if (!IsAuthorized())
            {
                TempData["Error"] = "Для изменения корзины необходимо войти в систему!";
                return RedirectToAction("SignIn", "Home");
            }

            HttpContext.Session.Remove("Cart");
            TempData["Message"] = "Корзина очищена!";
            return RedirectToAction("Index");
        }
    }
}
