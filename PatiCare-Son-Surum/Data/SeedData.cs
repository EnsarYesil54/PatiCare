using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VetTakip.Models;
namespace VetTakip.Data;

public static class SeedData {
    static void Check(IdentityResult r){ if(!r.Succeeded) throw new InvalidOperationException(string.Join("; ",r.Errors.Select(e=>e.Description))); }
    public static async Task InitializeAsync(IServiceProvider sp,IConfiguration cfg){
        var db=sp.GetRequiredService<ApplicationDbContext>();
        var roles=sp.GetRequiredService<RoleManager<IdentityRole>>();
        var users=sp.GetRequiredService<UserManager<IdentityUser>>();
        foreach(var name in new[]{"Admin","Veteriner","Uye"})
            if(!await roles.RoleExistsAsync(name)) Check(await roles.CreateAsync(new IdentityRole(name)));
        if(!(await users.GetUsersInRoleAsync("Admin")).Any()){
            var email=cfg["SeedAdmin:Email"] ?? "ogrencinumarasi@sakarya.edu.tr";
            var environment=sp.GetRequiredService<IHostEnvironment>();
            var pass=cfg["SeedAdmin:Password"];
            if(string.IsNullOrWhiteSpace(pass)){
                if(environment.IsDevelopment()) pass="sau";
                else throw new InvalidOperationException("İlk açılış için BASLAT.sh kullanın veya SeedAdmin__Password ayarlayın.");
            }
            var admin=new IdentityUser{UserName=email,Email=email,EmailConfirmed=true};
            admin.PasswordHash=users.PasswordHasher.HashPassword(admin,pass);
            Check(await users.CreateAsync(admin)); Check(await users.AddToRoleAsync(admin,"Admin"));
        }
        if(await db.Clinics.AnyAsync()) return;
        await using var tx=await db.Database.BeginTransactionAsync();
        var c=new Clinic{Name="PatiCare Sakarya",Address="Serdivan, Sakarya",OpensAt=new(9,0),ClosesAt=new(18,0)};
        var services=new[]{new ServiceOffering{Name="Genel muayene",DurationMinutes=30,Price=650},new ServiceOffering{Name="Aşı uygulaması",DurationMinutes=20,Price=450},new ServiceOffering{Name="Diş bakımı",DurationMinutes=60,Price=1200}};
        foreach(var s in services)c.Services.Add(s);
        var vetUser=new IdentityUser{UserName="ornek.hekim@paticare.example",Email="ornek.hekim@paticare.example"};
        Check(await users.CreateAsync(vetUser));Check(await users.AddToRoleAsync(vetUser,"Veteriner"));
        var v=new Veterinarian{FullName="Deniz Kaya",UserId=vetUser.Id,Specialties="Küçük hayvan ve koruyucu hekimlik"};
        foreach(var s in services)v.VeterinarianServices.Add(new(){ServiceOffering=s});
        foreach(var day in Enum.GetValues<DayOfWeek>().Where(d=>d!=DayOfWeek.Sunday)) v.Availabilities.Add(new(){DayOfWeek=day,StartsAt=c.OpensAt,EndsAt=c.ClosesAt});
        c.Veterinarians.Add(v);db.Add(c); await db.SaveChangesAsync();await tx.CommitAsync();
    }
}
