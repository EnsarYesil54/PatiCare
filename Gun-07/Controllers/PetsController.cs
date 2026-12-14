using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetTakip.Data;
using VetTakip.Models;
using VetTakip.Services;
namespace VetTakip.Controllers;
[Authorize(Roles="Uye,Admin")]
public class PetsController(ApplicationDbContext db,ClinicQueryService queries):Controller{
 string Uid=>User.FindFirstValue(ClaimTypes.NameIdentifier)!;
 public async Task<IActionResult> Index()=>View(await db.Pets.AsNoTracking().Where(x=>x.OwnerId==Uid).ToListAsync());
 public IActionResult Create()=>View(new Pet{BirthDate=DateOnly.FromDateTime(DateTime.Today)});
 public async Task<IActionResult> Edit(int id){var p=await db.Pets.SingleOrDefaultAsync(x=>x.Id==id && x.OwnerId==Uid);return p is null?NotFound():View(p);}
 [HttpPost,ValidateAntiForgeryToken]public Task<IActionResult> Create([Bind("Name,Species,Breed,BirthDate,WeightKg")]Pet input)=>Store(null,input);
 [HttpPost,ValidateAntiForgeryToken]public Task<IActionResult> Edit(int id,[Bind("Name,Species,Breed,BirthDate,WeightKg")]Pet input)=>Store(id,input);
 private async Task<IActionResult> Store(int? id,Pet input){
    var p=id.HasValue?await db.Pets.SingleOrDefaultAsync(x=>x.Id==id && x.OwnerId==Uid):new Pet{OwnerId=Uid};
    if(p is null)return NotFound();ModelState.Remove(nameof(Pet.OwnerId));
    if(input.BirthDate==default || input.BirthDate>DateOnly.FromDateTime(DateTime.Today))ModelState.AddModelError("BirthDate","Geçerli bir doğum tarihi girin.");
    if(!ModelState.IsValid)return View(input);
    p.Name=input.Name;p.Species=input.Species;p.Breed=input.Breed;p.WeightKg=input.WeightKg;p.BirthDate=input.BirthDate;
    if(!id.HasValue)db.Add(p);await db.SaveChangesAsync();return RedirectToAction(nameof(Index));}
 [HttpPost,ValidateAntiForgeryToken]public async Task<IActionResult> Delete(int id){
    if(await db.Appointments.AnyAsync(x=>x.PetId==id && x.OwnerId==Uid)){TempData["Error"]="Randevusu bulunan hasta silinemez.";return RedirectToAction(nameof(Index));}
    if(await db.Pets.Where(x=>x.Id==id && x.OwnerId==Uid).ExecuteDeleteAsync()==0)return NotFound();return RedirectToAction(nameof(Index));}
 public async Task<IActionResult> Vaccines(int id){var rows=await queries.Vaccines(id,Uid);if(rows is null)return NotFound();
    ViewBag.Pet=await db.Pets.SingleAsync(p=>p.Id==id && p.OwnerId==Uid);return View(rows);}
}
