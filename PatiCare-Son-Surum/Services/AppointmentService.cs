using Microsoft.EntityFrameworkCore;
using VetTakip.Data;
using VetTakip.Models;
namespace VetTakip.Services;
public record SlotDto(int VeterinarianId,string Veterinarian,DateTime StartsAt);
public record BookingResult(bool Success,string Message,int? Id=null);
public class AppointmentService(ApplicationDbContext db) {
 public Task<List<SlotDto>> Slots(int serviceId,DateOnly date,int? ignore=null) => FindSlots(serviceId,date,ignore);
 private async Task<List<SlotDto>> FindSlots(int serviceId,DateOnly date,int? ignore=null,int? bookedDuration=null){
    var result=new List<SlotDto>();
    if(date < DateOnly.FromDateTime(DateTime.Today) || date==DateOnly.MaxValue)return result;
    var s=await db.Services.AsNoTracking().Include(x=>x.Clinic).SingleOrDefaultAsync(x=>x.Id==serviceId);
    if(s?.Clinic is null || s.DurationMinutes<1)return result;
    var duration=bookedDuration ?? s.DurationMinutes;
    if(duration<1 || duration>480)return result;
    var vets=await db.Veterinarians.AsNoTracking().Include(v=>v.Availabilities)
        .Where(v=>v.ClinicId==s.ClinicId && v.VeterinarianServices.Any(l=>l.ServiceOfferingId==serviceId)).ToListAsync();
    var startDay=date.ToDateTime(TimeOnly.MinValue);var nextDay=startDay.AddDays(1);
    var busy=await db.Appointments.AsNoTracking().Where(a=>(ignore==null || a.Id!=ignore) && a.StartsAt>=startDay && a.StartsAt<nextDay &&
        a.Status!=AppointmentStatus.Rejected && a.Status!=AppointmentStatus.Cancelled)
        .Select(a=>new {a.VeterinarianId,a.StartsAt,a.DurationMinutes}).ToListAsync();
    foreach(var vet in vets)foreach(var window in vet.Availabilities.Where(a=>a.IsActive && a.DayOfWeek==date.DayOfWeek)){
        var start=date.ToDateTime(window.StartsAt>s.Clinic.OpensAt?window.StartsAt:s.Clinic.OpensAt);
        var end=date.ToDateTime(window.EndsAt<s.Clinic.ClosesAt?window.EndsAt:s.Clinic.ClosesAt);
        for(var t=start;t.AddMinutes(duration)<=end;t=t.AddMinutes(30)){
            if(t>DateTime.Now && !busy.Any(b=>b.VeterinarianId==vet.Id && b.StartsAt<t.AddMinutes(duration) && b.StartsAt.AddMinutes(b.DurationMinutes)>t))
                result.Add(new(vet.Id,vet.FullName,t));
        }
    }
    return result.Distinct().OrderBy(x=>x.StartsAt).ThenBy(x=>x.Veterinarian).ToList();
 }
 public async Task<BookingResult> Save(string owner,int petId,int serviceId,int vetId,DateTime startsAt,int? editId=null){
    if(startsAt<=DateTime.Now)return new(false,"Gelecekteki bir saati seçin.");
    await using var tx=await db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
    if(!await db.Pets.AnyAsync(x=>x.Id==petId && x.OwnerId==owner))return new(false,"Hayvan bulunamadı.");
    Appointment? a=null;
    if(editId.HasValue){a=await db.Appointments.SingleOrDefaultAsync(x=>x.Id==editId && x.OwnerId==owner);
        if(a is null || a.Status!=AppointmentStatus.Pending)return new(false,"Sadece kendi bekleyen randevunuzu değiştirebilirsiniz.");}
    var choices=await Slots(serviceId,DateOnly.FromDateTime(startsAt),editId);
    if(!choices.Any(x=>x.VeterinarianId==vetId && x.StartsAt==startsAt))
        return new(false,"Bu saat dolu veya hekim bu hizmet için müsait değil. Başka bir saat seçin.");
    var s=await db.Services.SingleAsync(x=>x.Id==serviceId);
    if(a is null){ a=new Appointment{OwnerId=owner};db.Appointments.Add(a);}
    a.PetId=petId;a.ServiceOfferingId=serviceId;a.VeterinarianId=vetId;a.StartsAt=startsAt;a.DurationMinutes=s.DurationMinutes;a.Price=s.Price;
    await db.SaveChangesAsync();await tx.CommitAsync();return new(true,"Randevunuz onay bekliyor.",a.Id);
 }
 public async Task<BookingResult> Decide(int id,string actor,bool admin,AppointmentStatus status,string? note){
    await using var tx=await db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
    var a=await db.Appointments.Include(x=>x.Veterinarian).FirstOrDefaultAsync(x=>x.Id==id && (admin || x.Veterinarian!.UserId==actor));
    if(a is null)return new(false,"Randevu bulunamadı.");
    if(a.Status==AppointmentStatus.Pending && (status==AppointmentStatus.Approved || status==AppointmentStatus.Rejected)){
        if(status==AppointmentStatus.Approved){
            // Önceden kaydedilmiş süre/ücret korunur. Mevcut randevu kendisiyle çakışmaz.
            var slots=await FindSlots(a.ServiceOfferingId,DateOnly.FromDateTime(a.StartsAt),a.Id,a.DurationMinutes);
            if(!slots.Any(x=>x.VeterinarianId==a.VeterinarianId && x.StartsAt==a.StartsAt))
                return new(false,"Randevu artık uygun değil: tarih geçmiş, hekim/hizmet ataması veya çalışma saatleri değişmiş ya da saat dolmuş olabilir. Üyeden talebi düzenlemesini isteyin.");
        }
        a.Status=status;
    }
    else if((a.Status==AppointmentStatus.Approved || a.Status==AppointmentStatus.Completed) && status==AppointmentStatus.Completed){
        if(a.StartsAt>DateTime.Now)return new(false,"Muayene başlamadan randevu tamamlanamaz.");
        if(string.IsNullOrWhiteSpace(note) || note.Trim().Length>2000)return new(false,"1–2000 karakterlik muayene notu yazın.");
        a.ExaminationNote=note.Trim();a.Status=status;
    }else return new(false,"Bu durum değişikliği yapılamaz.");
    await db.SaveChangesAsync();await tx.CommitAsync();return new(true,"Randevu güncellendi.",id);
 }
}
