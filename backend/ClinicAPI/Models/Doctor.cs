using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClinicAPI.Models;

public class Doctor
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int UserId { get; set; }

    [ForeignKey("UserId")]
    public User User { get; set; } = null!;

    [Required]
    [StringLength(200)]
    public string Specialization { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Biography { get; set; }

    [StringLength(200)]
    public string? Education { get; set; }

    [Range(0, 100)]
    public int YearsOfExperience { get; set; }

    [StringLength(100)]
    public string? LicenseNumber { get; set; }

    public string? ImageUrl { get; set; }

    public bool IsAvailable { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public ICollection<DoctorSchedule> Schedules { get; set; } = new List<DoctorSchedule>();
    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    public ICollection<DoctorService> DoctorServices { get; set; } = new List<DoctorService>();
}
