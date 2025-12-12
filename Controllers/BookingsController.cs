using AutoteenindusNet.Data;
using AutoteenindusNet.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AutoteenindusNet.Controllers
{
    public class BookingsController : Controller
    {
        private readonly AppDbContext _db;

        public BookingsController(AppDbContext db)
        {
            _db = db;
        }

        private bool IsLoggedIn() =>
            HttpContext.Session.GetInt32("UserId") != null;

        private bool IsAdmin() =>
            HttpContext.Session.GetString("IsAdmin") == "true";

        // GET: /Bookings
        public async Task<IActionResult> Index(string? date, int? serviceId)
        {
            var query = _db.Bookings
                .Include(b => b.Service)
                .AsQueryable();

            if (!string.IsNullOrEmpty(date))
            {
                query = query.Where(b => b.Date == date);
            }

            if (serviceId.HasValue && serviceId.Value > 0)
            {
                query = query.Where(b => b.ServiceId == serviceId.Value);
            }

            var bookings = await query
                .OrderBy(b => b.Date)
                .ThenBy(b => b.Time)
                .ToListAsync();

            var services = await _db.Services
                .OrderBy(s => s.Name)
                .ToListAsync();

            int? countForDate = null;
            if (!string.IsNullOrEmpty(date))
            {
                countForDate = await _db.Bookings.CountAsync(b => b.Date == date);
            }

            ViewBag.Services = services;
            ViewBag.SelectedDate = date;
            ViewBag.SelectedServiceId = serviceId;
            ViewBag.CountForDate = countForDate;
            ViewBag.IsAdmin = IsAdmin();
            ViewBag.CurrentUserId = HttpContext.Session.GetInt32("UserId");

            return View(bookings);
        }

        // GET: /Bookings/Create
        public async Task<IActionResult> Create()
        {
            if (!IsLoggedIn())
                return RedirectToAction("Login", "Account");

            var services = await _db.Services.OrderBy(s => s.Name).ToListAsync();
            ViewBag.Services = services;

            var model = new Booking
            {
                Date = DateTime.Today.ToString("yyyy-MM-dd"),
                Time = "10:00"
            };

            return View(model);
        }

        // POST: /Bookings/Create
        [HttpPost]
        public async Task<IActionResult> Create(Booking booking)
        {
            if (!IsLoggedIn())
                return RedirectToAction("Login", "Account");

            var services = await _db.Services.OrderBy(s => s.Name).ToListAsync();
            ViewBag.Services = services;

            if (!ModelState.IsValid)
            {
                return View(booking);
            }

            // привязываем бронь к залогиненному пользователю
            var userId = HttpContext.Session.GetInt32("UserId");
            booking.UserId = userId;

            _db.Bookings.Add(booking);
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Index), new { date = booking.Date, serviceId = (int?)null });
        }

        // GET: /Bookings/Delete/5  (только админ)
        public async Task<IActionResult> Delete(int id)
        {
            if (!IsAdmin()) return Forbid();

            var booking = await _db.Bookings
                .Include(b => b.Service)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (booking == null) return NotFound();

            return View(booking);
        }

        // POST: /Bookings/Delete/5  (только админ)
        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (!IsAdmin()) return Forbid();

            var booking = await _db.Bookings.FindAsync(id);
            if (booking != null)
            {
                _db.Bookings.Remove(booking);
                await _db.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
