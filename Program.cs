using AutoteenindusNet.Data;
using AutoteenindusNet.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// -------------------------------------------------------------
// 1. ???????
// -------------------------------------------------------------

// MVC
builder.Services.AddControllersWithViews();

// EF Core + SQLite (???? ? DataFiles/autoteenindus.db)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(connectionString));

// ??????
builder.Services.AddSession(options =>
{
    options.Cookie.HttpOnly = true;
    options.IdleTimeout = TimeSpan.FromMinutes(60);
});

// -------------------------------------------------------------
// 2. ????? ?????????? + ???????? ??
// -------------------------------------------------------------

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    //  ?????? ?????? — ?????? ??
    db.Database.EnsureDeleted();
    db.Database.EnsureCreated();

    // ---- ?????: nimi = admin, parool = 123 ----
    if (!db.Users.Any(u => u.Nimi == "admin"))
    {
        db.Users.Add(new User
        {
            Nimi = "admin",
            Password = "123",
            IsAdmin = true
        });
    }

    // ---- 3 ????????? ?????? ----
    if (!db.Services.Any())
    {
        db.Services.AddRange(
            new Service
            {
                Name = "Õlivahetus",
                Description = "Mootori õlivahetus ja filtri vahetus",
                Price = 79.90m,
                DurationMinutes = 60
            },
            new Service
            {
                Name = "Rehvi vahetus",
                Description = "Suve- ja talverehvide vahetus (4 tk)",
                Price = 39.90m,
                DurationMinutes = 45
            },

            new Service
            {
                Name = "Diagnostika",
                Description = "Kompuuterdiagnostika ja veakoodide lugemine",
                Price = 49.90m,
                DurationMinutes = 30
            }
        );
    }

    db.SaveChanges();
}

// -------------------------------------------------------------
// 3. PIPELINE
// -------------------------------------------------------------

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession();
app.UseAuthorization();

// ????????? ???????? — ????????????
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Bookings}/{action=Index}/{id?}");

app.Run();
