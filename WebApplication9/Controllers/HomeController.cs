using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication9.Models;
using System.Diagnostics;
using BCrypt.Net;

namespace WebApplication9.Controllers
{
    public class HomeController : Controller
    {
        private readonly AuthDbContext _context;

        public HomeController(AuthDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var userLogin = HttpContext.Session.GetString("UserLogin");
            var userRole = HttpContext.Session.GetString("UserRole");
            
            ViewData["UserLogin"] = userLogin;
            ViewData["UserRole"] = userRole;

            if (TempData["Message"] != null)
            {
                ViewData["Message"] = TempData["Message"];
            }
            if (TempData["Error"] != null)
            {
                ViewData["Error"] = TempData["Error"];
            }

            return View();
        }

        public IActionResult SignIn()
        {
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString("UserLogin")))
            {
                return RedirectToAction("Index");
            }
            return View();
        }

        [HttpPost]
        public IActionResult SignIn(string login, string password)
        {
            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                TempData["Error"] = "Заполните все поля!";
                return View();
            }

            var user = _context.Users.FirstOrDefault(u => u.Login == login);
            
            if (user == null)
            {
                TempData["Error"] = "Неверный логин или пароль!";
                return View();
            }

            bool passwordValid = false;

            if (user.Password.StartsWith("$2a$") || user.Password.StartsWith("$2b$") || user.Password.StartsWith("$2y$"))
            {
                passwordValid = BCrypt.Net.BCrypt.Verify(password, user.Password);
            }
            else
            {
                passwordValid = user.Password == password;
                
                if (passwordValid)
                {
                    user.Password = BCrypt.Net.BCrypt.HashPassword(password);
                    _context.SaveChanges();
                }
            }
            
            if (passwordValid)
            {
                HttpContext.Session.SetString("UserLogin", user.Login);
                HttpContext.Session.SetString("UserRole", user.Role);
                
                TempData["Message"] = $"Успешный вход как {user.Login} ({user.Role})!";
                return RedirectToAction("Index");
            }
            else
            {
                TempData["Error"] = "Неверный логин или пароль!";
                return View();
            }
        }

        public IActionResult SignUp()
        {
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString("UserLogin")))
            {
                return RedirectToAction("Index");
            }
            return View();
        }

        [HttpPost]
        public IActionResult SignUp(string login, string password, string confirmPassword, string role)
        {
            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                TempData["Error"] = "Заполните все поля!";
                return View();
            }

            if (password != confirmPassword)
            {
                TempData["Error"] = "Пароли не совпадают!";
                return View();
            }

            var existingUser = _context.Users.FirstOrDefault(u => u.Login == login);
            if (existingUser != null)
            {
                TempData["Error"] = "Пользователь с таким логином уже существует!";
                return View();
            }

            var hashedPassword = BCrypt.Net.BCrypt.HashPassword(password);

            var newUser = new User
            {
                Login = login,
                Password = hashedPassword,
                Role = role
            };

            _context.Users.Add(newUser);
            _context.SaveChanges();

            HttpContext.Session.SetString("UserLogin", newUser.Login);
            HttpContext.Session.SetString("UserRole", newUser.Role);

            TempData["Message"] = $"Пользователь {login} успешно зарегистрирован как {role}!";
            return RedirectToAction("Index");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            TempData["Message"] = "Вы вышли из системы!";
            return RedirectToAction("Index");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
