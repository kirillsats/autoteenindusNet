using AutoteenindusNet.Data;
using AutoteenindusNet.Models;
using Microsoft.AspNetCore.Mvc;

namespace AutoteenindusNet.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _db;

        public AccountController(AppDbContext db)
        {
            _db = db;
        }

        // ---------------- LOGIN ----------------

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string nimi, string password)
        {
            if (string.IsNullOrEmpty(nimi) || string.IsNullOrEmpty(password))
            {
                ViewBag.Error = "Nimi ja parool on kohustuslikud.";
                return View();
            }

            var user = _db.Users.FirstOrDefault(u => u.Nimi == nimi && u.Password == password);

            if (user == null)
            {
                ViewBag.Error = "Vale nimi või parool.";
                return View();
            }

            HttpContext.Session.SetInt32("UserId", user.Id);
            HttpContext.Session.SetString("Nimi", user.Nimi);
            HttpContext.Session.SetString("IsAdmin", user.IsAdmin ? "true" : "false");

            return RedirectToAction("Index", "Bookings");
        }

        // ---------------- REGISTER ----------------

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(string nimi, string password)
        {
            if (string.IsNullOrEmpty(nimi) || string.IsNullOrEmpty(password))
            {
                ViewBag.Error = "Nimi ja parool on kohustuslikud.";
                return View();
            }

            if (_db.Users.Any(u => u.Nimi == nimi))
            {
                ViewBag.Error = "Selline nimi juba eksisteerib.";
                return View();
            }

            _db.Users.Add(new User
            {
                Nimi = nimi,
                Password = password,
                IsAdmin = false
            });

            _db.SaveChanges();

            return RedirectToAction("Login");
        }

        // ---------------- LOGOUT ----------------

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
