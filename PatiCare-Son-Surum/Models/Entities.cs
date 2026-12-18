using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace VetTakip.Models;

public class Clinic {
    public int Id { get; set; }
    [Required, StringLength(100)] public string Name { get; set; } = "";
    [StringLength(250)] public string Address { get; set; } = "";
    [Required] public TimeOnly OpensAt { get; set; } = new(9, 0);
    [Required] public TimeOnly ClosesAt { get; set; } = new(18, 0);
    public ICollection<ServiceOffering> Services { get; set; } = new List<ServiceOffering>();
    public ICollection<Veterinarian> Veterinarians { get; set; } = new List<Veterinarian>();
}
public class ServiceOffering {
    public int Id { get; set; }
    [Required, StringLength(100)] public string Name { get; set; } = "";
    [Range(5, 480)] public int DurationMinutes { get; set; } = 30;
    [Range(0, 100000)] public decimal Price { get; set; }
    public int ClinicId { get; set; }
    public Clinic? Clinic { get; set; }
    public ICollection<VeterinarianService> VeterinarianServices { get; set; } = new List<VeterinarianService>();
}
public class Veterinarian {
    public int Id { get; set; }
    [Required, StringLength(100)] public string FullName { get; set; } = "";
    [Required] public string UserId { get; set; } = "";
    public IdentityUser? User { get; set; }
    public string Specialties { get; set; } = "";
    public int ClinicId { get; set; }
    public Clinic? Clinic { get; set; }
    public ICollection<VeterinarianService> VeterinarianServices { get; set; } = new List<VeterinarianService>();
    public ICollection<Availability> Availabilities { get; set; } = new List<Availability>();
}
public class VeterinarianService { public int VeterinarianId { get; set; } public Veterinarian? Veterinarian { get; set; } public int ServiceOfferingId { get; set; } public ServiceOffering? ServiceOffering { get; set; } }
public class Availability {
    public int Id { get; set; }
    public int VeterinarianId { get; set; }
    public Veterinarian? Veterinarian { get; set; }
    public DayOfWeek DayOfWeek { get; set; }
    public TimeOnly StartsAt { get; set; }
    public TimeOnly EndsAt { get; set; }
    public bool IsActive { get; set; } = true;
}
public class Pet {
    public int Id { get; set; }
    [Required, StringLength(80)] public string Name { get; set; } = "";
    [Required, StringLength(50)] public string Species { get; set; } = "";
    [Required(ErrorMessage="Irk bilgisi gereklidir. Bilinmiyorsa Bilinmiyor yazın."), StringLength(60)] public string Breed { get; set; } = "";
    [DataType(DataType.Date)] public DateOnly BirthDate { get; set; }
    [Range(0.01, 300)] public decimal WeightKg { get; set; }
    [Required] public string OwnerId { get; set; } = "";
    public IdentityUser? Owner { get; set; }
    public ICollection<VaccineRecord> Vaccines { get; set; } = new List<VaccineRecord>();
    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}
public class VaccineRecord {
    public int Id { get; set; }
    [Required, StringLength(100)] public string VaccineName { get; set; } = "";
    public DateOnly GivenOn { get; set; }
    public DateOnly? NextDoseOn { get; set; }
    public int PetId { get; set; }
    public Pet? Pet { get; set; }
}
public enum AppointmentStatus { Pending, Approved, Rejected, Completed, Cancelled }
public class Appointment {
    public int Id { get; set; }
    public int PetId { get; set; }
    public Pet? Pet { get; set; }
    public int ServiceOfferingId { get; set; }
    public ServiceOffering? ServiceOffering { get; set; }
    public int VeterinarianId { get; set; }
    public Veterinarian? Veterinarian { get; set; }
    public DateTime StartsAt { get; set; }
    public int DurationMinutes { get; set; }
    public decimal Price { get; set; }
    public AppointmentStatus Status { get; set; } = AppointmentStatus.Pending;
    [StringLength(2000)] public string? ExaminationNote { get; set; }
    [Required] public string OwnerId { get; set; } = "";
    public IdentityUser? Owner { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
