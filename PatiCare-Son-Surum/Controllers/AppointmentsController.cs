using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetTakip.Data;
using VetTakip.Models;
using VetTakip.Services;
namespace VetTakip.Controllers;
[Authorize]
public class AppointmentsController(ApplicationDbContext db,AppointmentService bookings):Controller{
 string Uid=>User.FindFirstValue(ClaimTypes.NameIdentifier)!;
 IQueryable<Appointment> Rows()=>db.Appointments.Include(x=>x.Pet).Include(x=>x.ServiceOffering).Include(x=>x.Veterinarian);
 [Authorize(Roles="Uye,Admin")] public async Task<IActionResult> Index()=>View(await Rows().Where(x=>x.OwnerId==Uid).OrderByDescending(x=>x.StartsAt).ToListAsync());
 async Task<IActionResult> Form(int? id){ViewBag.Pets=await db.Pets.Where(x=>x.OwnerId==Uid).ToListAsync();ViewBag.Services=await db.Services.ToListAsync();ViewBag.EditId=id;return View("Create");}
 [Authorize(Roles="Uye,Admin")] public Task<IActionResult> Create()=>Form(null);
 [Authorize(Roles="Uye,Admin")] public async Task<IActionResult> Edit(int id){
    var a=await Rows().SingleOrDefaultAsync(x=>x.Id==id && x.OwnerId==Uid && x.Status==AppointmentStatus.Pending);
    if(a is null)return NotFound();ViewBag.Original=a;return await Form(id);}
 [HttpPost,Authorize(Roles="Uye,Admin"),ValidateAntiForgeryToken]
 public async Task<IActionResult> Save(int? id,int petId,int serviceId,int vetId,DateTime startsAt){
    var r=await bookings.Save(Uid,petId,serviceId,vetId,startsAt,id);
    if(!r.Success){ModelState.AddModelError("",r.Message);return await Form(id);}TempData["Notice"]=r.Message;return RedirectToAction(nameof(Index));}
 [HttpPost,Authorize(Roles="Uye,Admin"),ValidateAntiForgeryToken]
 public async Task<IActionResult> Delete(int id){
    var n=await db.Appointments.Where(x=>x.Id==id && x.OwnerId==Uid && (x.Status==AppointmentStatus.Pending || x.Status==AppointmentStatus.Rejected)).ExecuteDeleteAsync();
    if(n==0)return NotFound();return RedirectToAction(nameof(Index));}
 [Authorize(Roles="Admin,Veteriner")] public async Task<IActionResult> Manage()=>View(await Rows().Where(x=>User.IsInRole("Admin") || x.Veterinarian!.UserId==Uid).OrderByDescending(x=>x.StartsAt).ToListAsync());
 [HttpPost,Authorize(Roles="Admin,Veteriner"),ValidateAntiForgeryToken]
 public async Task<IActionResult> Decide(int id,AppointmentStatus status,string? note){
    var r=await bookings.Decide(id,Uid,User.IsInRole("Admin"),status,note);TempData[r.Success?"Notice":"Error"]=r.Message;return RedirectToAction(nameof(Manage));}
}
