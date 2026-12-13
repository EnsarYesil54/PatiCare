using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using VetTakip.Models;
namespace VetTakip.Data;
public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext(options) {
    public DbSet<Clinic> Clinics => Set<Clinic>();
    public DbSet<ServiceOffering> Services => Set<ServiceOffering>();
    public DbSet<Veterinarian> Veterinarians => Set<Veterinarian>();
    public DbSet<VeterinarianService> VeterinarianServices => Set<VeterinarianService>();
    public DbSet<Availability> Availabilities => Set<Availability>();
    public DbSet<Pet> Pets => Set<Pet>();
    public DbSet<VaccineRecord> VaccineRecords => Set<VaccineRecord>();
    public DbSet<Appointment> Appointments => Set<Appointment>();
    protected override void OnModelCreating(ModelBuilder b) {
        base.OnModelCreating(b);
        b.Entity<VeterinarianService>().HasKey(x => new { x.VeterinarianId, x.ServiceOfferingId });
        b.Entity<Appointment>().Property(x => x.Price).HasPrecision(10, 2);
        b.Entity<ServiceOffering>().Property(x => x.Price).HasPrecision(10, 2);
        b.Entity<Appointment>().HasIndex(x => new { x.VeterinarianId, x.StartsAt });
    }
}
