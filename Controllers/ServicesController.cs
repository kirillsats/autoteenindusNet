using AutoteenindusNet.Data;
using AutoteenindusNet.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AutoteenindusNet.Controllers;

public class ServicesController : Controller
{
    private readonly AppDbContext _db;

    public ServicesController(AppDbContext db)
    {
        _db = db;
    }

    private bool IsAdmin()
    {
        return HttpContext.Session.GetString("IsAdmin") == "true";
    }

    // GET: /Services
    public async Task<IActionResult> Index()
    {
        var services = await _db.Services.ToListAsync();
        ViewBag.IsAdmin = IsAdmin();
        return View(services); // <-- ВАЖНО: передаём список в модель
    }

    // GET: /Services/Create
    public IActionResult Create()
    {
        if (!IsAdmin()) return Forbid();
        return View();
    }

    // POST: /Services/Create
    [HttpPost]
    public async Task<IActionResult> Create(Service service)
    {
        if (!IsAdmin()) return Forbid();

        if (!ModelState.IsValid)
            return View(service);

        _db.Services.Add(service);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // GET: /Services/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        if (!IsAdmin()) return Forbid();

        var service = await _db.Services.FindAsync(id);
        if (service == null) return NotFound();
        return View(service);
    }

    // POST: /Services/Edit/5
    [HttpPost]
    public async Task<IActionResult> Edit(int id, Service service)
    {
        if (!IsAdmin()) return Forbid();
        if (id != service.Id) return NotFound();

        if (!ModelState.IsValid)
            return View(service);

        _db.Services.Update(service);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // GET: /Services/Delete/5
    public async Task<IActionResult> Delete(int id)
    {
        if (!IsAdmin()) return Forbid();

        var service = await _db.Services.FindAsync(id);
        if (service == null) return NotFound();
        return View(service);
    }

    // POST: /Services/DeleteConfirmed/5
    [HttpPost, ActionName("DeleteConfirmed")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        if (!IsAdmin()) return Forbid();

        var service = await _db.Services.FindAsync(id);
        if (service != null)
        {
            _db.Services.Remove(service);
            await _db.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }
}
