using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetTakip.Data;
using VetTakip.Models;
namespace VetTakip.Controllers;
[Authorize(Roles="Admin")]
public class AdminController(ApplicationDbContext db,UserManager<IdentityUser> users):Controller{
 public IActionResult Report()=>View();
 public async Task<IActionResult> Index(){ViewBag.Pets=await db.Pets.CountAsync();ViewBag.Appointments=await db.Appointments.CountAsync();ViewBag.Vets=await db.Veterinarians.CountAsync();return View();}
 private IActionResult Block(string message,string action){TempData["Error"]=message;return RedirectToAction(action);}
 public async Task<IActionResult> Clinic()=>View(await db.Clinics.SingleAsync());
 [HttpPost,ValidateAntiForgeryToken]public async Task<IActionResult> Clinic([Bind("Name,Address,OpensAt,ClosesAt")] Clinic input){
    if(input.OpensAt>=input.ClosesAt)ModelState.AddModelError("","Kapanış açılıştan sonra olmalı.");
    if(!ModelState.IsValid)return View(input);
    var c=await db.Clinics.SingleAsync();c.Name=input.Name;c.Address=input.Address;c.OpensAt=input.OpensAt;c.ClosesAt=input.ClosesAt;await db.SaveChangesAsync();return RedirectToAction(nameof(Index));}
 public async Task<IActionResult> Services()=>View(await db.Services.Include(x=>x.Clinic).ToListAsync());
 public async Task<IActionResult> CreateService()=>await ServiceForm(null);
 public async Task<IActionResult> EditService(int id)=>await ServiceForm(id);
 private async Task<IActionResult> ServiceForm(int? id){var s=id.HasValue?await db.Services.FindAsync(id.Value):new ServiceOffering();if(s is null)return NotFound();ViewBag.Clinics=await db.Clinics.ToListAsync();return View(s);}
 [HttpPost,ValidateAntiForgeryToken]public Task<IActionResult> CreateService([Bind("Name,Price,DurationMinutes,ClinicId")]ServiceOffering input)=>StoreService(null,input);
 [HttpPost,ValidateAntiForgeryToken]public Task<IActionResult> EditService(int id,[Bind("Name,Price,DurationMinutes,ClinicId")]ServiceOffering input)=>StoreService(id,input);
 private async Task<IActionResult> StoreService(int? id,ServiceOffering input){
    if(!await db.Clinics.AnyAsync(c=>c.Id==input.ClinicId))ModelState.AddModelError("","Klinik bulunamadı.");
    if(!ModelState.IsValid){ViewBag.Clinics=await db.Clinics.ToListAsync();return View(input);}
    var s=id.HasValue?await db.Services.FindAsync(id.Value):new ServiceOffering();if(s is null)return NotFound();
    if(!id.HasValue)db.Add(s);s.Name=input.Name;s.DurationMinutes=input.DurationMinutes;s.Price=input.Price;s.ClinicId=input.ClinicId;
    await db.SaveChangesAsync();return RedirectToAction(nameof(Services));}
 [HttpPost,ValidateAntiForgeryToken]public async Task<IActionResult> DeleteService(int id){
    if(await db.Appointments.AnyAsync(x=>x.ServiceOfferingId==id))return Block("Randevu geçmişi bulunan hizmet silinemez.",nameof(Services));
    await db.Services.Where(x=>x.Id==id).ExecuteDeleteAsync();return RedirectToAction(nameof(Services));}
 public async Task<IActionResult> Veterinarians()=>View(await db.Veterinarians.Include(x=>x.Clinic).ToListAsync());
 async Task Lookups(){ViewBag.Clinics=await db.Clinics.ToListAsync();ViewBag.Services=await db.Services.ToListAsync();}
 public async Task<IActionResult> CreateVeterinarian(){await Lookups();return View("Vet",new VetInput());}
 public async Task<IActionResult> EditVeterinarian(int id){var v=await db.Veterinarians.Include(x=>x.User).Include(x=>x.VeterinarianServices).SingleOrDefaultAsync(x=>x.Id==id);
    if(v is null)return NotFound();await Lookups();return View("Vet",new VetInput{Id=id,Email=v.User!.Email!,FullName=v.FullName,Specialties=v.Specialties,ServiceIds=v.VeterinarianServices.Select(x=>x.ServiceOfferingId).ToArray()});}
 [HttpPost,ValidateAntiForgeryToken]public async Task<IActionResult> StoreVet(VetInput input){
    if(input.Id==0 && (input.Password?.Length??0)<6)ModelState.AddModelError("Password","En az 6 karakter girin.");
    var ids=input.ServiceIds.Distinct().ToArray();
    if(ids.Length==0 || await db.Services.CountAsync(x=>ids.Contains(x.Id))!=ids.Length)ModelState.AddModelError("","En az bir geçerli hizmet seçin.");
    if(!ModelState.IsValid){await Lookups();return View("Vet",input);}
    await using var tx=await db.Database.BeginTransactionAsync();
    var v=input.Id==0?new Veterinarian():await db.Veterinarians.Include(x=>x.VeterinarianServices).SingleOrDefaultAsync(x=>x.Id==input.Id);
    if(v is null)return NotFound();
    if(input.Id==0){var u=new IdentityUser{UserName=input.Email,Email=input.Email};var r=await users.CreateAsync(u,input.Password!);
        if(r.Succeeded)r=await users.AddToRoleAsync(u,"Veteriner");
        if(!r.Succeeded){foreach(var e in r.Errors)ModelState.AddModelError("",e.Description);await Lookups();return View("Vet",input);}
        v.UserId=u.Id;v.ClinicId=(await db.Clinics.SingleAsync()).Id;db.Add(v);}
    v.FullName=input.FullName;v.Specialties=input.Specialties;
    foreach(var link in v.VeterinarianServices.Where(x=>!ids.Contains(x.ServiceOfferingId)).ToList())db.Remove(link);
    foreach(var id in ids.Where(id=>v.VeterinarianServices.All(x=>x.ServiceOfferingId!=id)))v.VeterinarianServices.Add(new(){ServiceOfferingId=id});
    await db.SaveChangesAsync();await tx.CommitAsync();return RedirectToAction(nameof(Veterinarians));}
 [HttpPost,ValidateAntiForgeryToken]public async Task<IActionResult> DeleteVet(int id){
    if(await db.Appointments.AnyAsync(x=>x.VeterinarianId==id))return Block("Hasta geçmişine bağlı hekim silinemez.",nameof(Veterinarians));
    var v=await db.Veterinarians.Include(x=>x.User).SingleOrDefaultAsync(x=>x.Id==id);if(v is null)return NotFound();
    db.Remove(v);db.Remove(v.User!);await db.SaveChangesAsync();return RedirectToAction(nameof(Veterinarians));}
 public async Task<IActionResult> Availability()=>View(await db.Availabilities.Include(x=>x.Veterinarian).OrderBy(x=>x.DayOfWeek).ToListAsync());
 public async Task<IActionResult> CreateAvailability(int? id){ViewBag.Vets=await db.Veterinarians.ToListAsync();var a=id.HasValue?await db.Availabilities.FindAsync(id.Value):new Models.Availability{StartsAt=new(9,0),EndsAt=new(18,0)};return a is null?NotFound():View(a);}
 [HttpPost,ValidateAntiForgeryToken]public async Task<IActionResult> CreateAvailability(int? id,[Bind("VeterinarianId,DayOfWeek,StartsAt,EndsAt")]Availability input){
    if(input.EndsAt<=input.StartsAt || !Enum.IsDefined(input.DayOfWeek) || !await db.Veterinarians.AnyAsync(x=>x.Id==input.VeterinarianId))ModelState.AddModelError("","Geçerli bir hekim, gün ve saat aralığı girin.");
    if(!ModelState.IsValid){ViewBag.Vets=await db.Veterinarians.ToListAsync();return View(input);}
    var a=id.HasValue?await db.Availabilities.FindAsync(id.Value):new Models.Availability();if(a is null)return NotFound();if(!id.HasValue)db.Add(a);
    a.StartsAt=input.StartsAt;a.EndsAt=input.EndsAt;a.DayOfWeek=input.DayOfWeek;a.VeterinarianId=input.VeterinarianId;await db.SaveChangesAsync();return RedirectToAction(nameof(Availability));}
 [HttpPost,ValidateAntiForgeryToken]public async Task<IActionResult> DeleteAvailability(int id){await db.Availabilities.Where(x=>x.Id==id).ExecuteDeleteAsync();return RedirectToAction(nameof(Availability));}
 public async Task<IActionResult> Vaccines()=>View(await db.VaccineRecords.Include(x=>x.Pet).OrderByDescending(x=>x.GivenOn).ToListAsync());
 public Task<IActionResult> CreateVaccine()=>VaccineForm(null);
 public Task<IActionResult> EditVaccine(int id)=>VaccineForm(id);
 private async Task<IActionResult> VaccineForm(int? id){ViewBag.Pets=await db.Pets.ToListAsync();var v=id.HasValue?await db.VaccineRecords.FindAsync(id.Value):new VaccineRecord{GivenOn=DateOnly.FromDateTime(DateTime.Today)};return v is null?NotFound():View(v);}
 [HttpPost,ValidateAntiForgeryToken]public Task<IActionResult> CreateVaccine([Bind("VaccineName,PetId,GivenOn,NextDoseOn")]VaccineRecord input)=>StoreVaccine(null,input);
 [HttpPost,ValidateAntiForgeryToken]public Task<IActionResult> EditVaccine(int id,[Bind("VaccineName,PetId,GivenOn,NextDoseOn")]VaccineRecord input)=>StoreVaccine(id,input);
 private async Task<IActionResult> StoreVaccine(int? id,VaccineRecord input){
    if(input.GivenOn==default || input.GivenOn>DateOnly.FromDateTime(DateTime.Today) || input.NextDoseOn<=input.GivenOn || !await db.Pets.AnyAsync(x=>x.Id==input.PetId))
        ModelState.AddModelError("","Hayvan ve aşı tarihlerini kontrol edin. Sonraki doz uygulama tarihinden sonra olmalı.");
    if(!ModelState.IsValid){ViewBag.Pets=await db.Pets.ToListAsync();return View(input);}
    var v=id.HasValue?await db.VaccineRecords.FindAsync(id.Value):new VaccineRecord();if(v is null)return NotFound();if(!id.HasValue)db.Add(v);
    v.VaccineName=input.VaccineName;v.GivenOn=input.GivenOn;v.NextDoseOn=input.NextDoseOn;v.PetId=input.PetId;await db.SaveChangesAsync();return RedirectToAction(nameof(Vaccines));}
 [HttpPost,ValidateAntiForgeryToken]public async Task<IActionResult> DeleteVaccine(int id){await db.VaccineRecords.Where(x=>x.Id==id).ExecuteDeleteAsync();return RedirectToAction(nameof(Vaccines));}
}
