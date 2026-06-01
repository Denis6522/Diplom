using Diplom.Data;
using Diplom.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Diplom.Controllers
{
    [AllowAnonymous]
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Account/Register
        public IActionResult Register()
        {
            return View();
        }

        // POST: /Account/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(Client model, string password)
        {
            // Проверка пароля
            if (string.IsNullOrEmpty(password) || password.Length < 4 || password.Length > 30)
            {
                ModelState.AddModelError("password", "Пароль должен быть от 4 до 30 символов");
            }

            if (ModelState.IsValid)
            {
                var existing = await _context.Clients.FirstOrDefaultAsync(c => c.Email == model.Email);
                if (existing != null)
                {
                    ModelState.AddModelError("Email", "Пользователь с таким email уже существует");
                    return View(model);
                }

                var client = new Client
                {
                    FullName = model.FullName,
                    Phone = model.Phone,
                    Email = model.Email,
                    Password = password,
                    CreatedDate = DateTime.Now,
                    Role = "User"
                };

                _context.Clients.Add(client);
                await _context.SaveChangesAsync();

                await SignInUser(client.Email, client.FullName, client.Role);
                return RedirectToAction("Index", "Calculation");
            }
            return View(model);
        }

        // GET: /Account/Login
        public IActionResult Login()
        {
            return View();
        }

        // POST: /Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string email, string password)
        {
            var client = await _context.Clients.FirstOrDefaultAsync(c => c.Email == email);
            if (client != null && client.Password == password)
            {
                await SignInUser(client.Email, client.FullName, client.Role);
                return RedirectToAction("Index", "Calculation");
            }

            ModelState.AddModelError(string.Empty, "Неверный email или пароль");
            return View();
        }

        // POST: /Account/Logout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Calculation");
        }

        private async Task SignInUser(string email, string fullName, string role)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, email),
                new Claim(ClaimTypes.GivenName, fullName),
                new Claim(ClaimTypes.Role, role) // добавляем роль
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);
        }
    }
}