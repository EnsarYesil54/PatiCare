using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetTakip.Data;
using VetTakip.Services;
namespace VetTakip.Controllers;
[ApiController,Route("api"),Authorize]
public class ApiController(ApplicationDbContext db,AppointmentService bookings,ClinicQueryService queries):ControllerBase{
 string Uid=>User.FindFirstValue(ClaimTypes.NameIdentifier)!;
 [AllowAnonymous,HttpGet("veterinarians")]public async Task<IActionResult> Vets(int? serviceId)=>Ok(await queries.Vets(serviceId));
 [HttpGet("availability")]public async Task<IActionResult> Slots(int serviceId,DateOnly date,int? editId){
    if(date==default || serviceId<=0)return BadRequest(new{message="Hizmet ve tarih gerekli."});
    if(!await db.Services.AnyAsync(x=>x.Id==serviceId))return NotFound();
    if(editId.HasValue && !await db.Appointments.AnyAsync(x=>x.Id==editId && x.OwnerId==Uid && x.Status==Models.AppointmentStatus.Pending))return NotFound();
    return Ok(await bookings.Slots(serviceId,date,editId));}
 [HttpGet("pets/{petId:int}/vaccines")]public async Task<IActionResult> Vaccines(int petId){
    var rows=await queries.Vaccines(petId,Uid);return rows is null?NotFound():Ok(rows);}
 [HttpGet("reports/revenue"),Authorize(Roles="Admin")]public async Task<IActionResult> Report(DateOnly? from,DateOnly? to)=>from>to?BadRequest(new{message="Tarih sırası hatalı."}):Ok(await queries.Revenue(from,to));
 [HttpPost("appointments"),Authorize(Roles="Uye,Admin"),ValidateAntiForgeryToken]public async Task<IActionResult> Create(BookingInput input){
    var r=await bookings.Save(Uid,input.PetId,input.ServiceId,input.VetId,input.StartsAt);
    return r.Success?CreatedAtAction(nameof(Detail),new{id=r.Id},r):BadRequest(r);}
 [HttpGet("appointments/{id:int}")]public async Task<IActionResult> Detail(int id){
    var row=await db.Appointments.Where(x=>x.Id==id && x.OwnerId==Uid).Select(x=>new {x.Id,x.PetId,x.VeterinarianId,x.StartsAt,x.DurationMinutes,x.Price,Status=x.Status.ToString()}).SingleOrDefaultAsync();
    return row is null?NotFound():Ok(row);}
}
public record BookingInput(int PetId,int ServiceId,int VetId,DateTime StartsAt);
