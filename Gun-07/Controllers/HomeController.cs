using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetTakip.Data;
namespace VetTakip.Controllers;
public class HomeController(ApplicationDbContext db) : Controller {
    public async Task<IActionResult> Index() { ViewBag.Clinic=await db.Clinics.SingleAsync(); ViewBag.Services=await db.Services.Include(x=>x.Clinic).AsNoTracking().ToListAsync(); ViewBag.Vets=await db.Veterinarians.AsNoTracking().ToListAsync(); return View(); }
}
