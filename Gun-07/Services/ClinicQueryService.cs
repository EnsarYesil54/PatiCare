using Microsoft.EntityFrameworkCore;
using VetTakip.Data;
using VetTakip.Models;
namespace VetTakip.Services;
public record VeterinarianDto(int Id,string FullName,string Specialties,string Clinic);
public record VaccineDto(int PetId,string PetName,string VaccineName,DateOnly GivenOn,DateOnly? NextDoseOn);
public record RevenueDto(string Service,int Count,decimal Total);
public class ClinicQueryService(ApplicationDbContext db) {
 public Task<List<VeterinarianDto>> Vets(int? serviceId)=>db.Veterinarians.AsNoTracking()
    .Where(v=>serviceId==null || v.VeterinarianServices.Any(s=>s.ServiceOfferingId==serviceId))
    .OrderBy(v=>v.FullName).Select(v=>new VeterinarianDto(v.Id,v.FullName,v.Specialties,v.Clinic!.Name)).ToListAsync();
 public async Task<List<VaccineDto>?> Vaccines(int petId,string owner){
    if(!await db.Pets.AnyAsync(p=>p.Id==petId && p.OwnerId==owner))return null;
    return await db.VaccineRecords.AsNoTracking().Where(x=>x.PetId==petId && x.Pet!.OwnerId==owner).OrderByDescending(x=>x.GivenOn)
    .Select(x=>new VaccineDto(x.PetId,x.Pet!.Name,x.VaccineName,x.GivenOn,x.NextDoseOn)).ToListAsync();
 }
}
