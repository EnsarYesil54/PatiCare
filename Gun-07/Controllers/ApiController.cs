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
}
