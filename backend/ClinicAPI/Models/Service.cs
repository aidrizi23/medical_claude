using System.ComponentModel.DataAnnotations;

namespace ClinicAPI.Models;

public class Service
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(200)]
    public string NameSq { get; set; } = string.Empty; // Albanian

    [Required]
    [StringLength(200)]
    public string NameEn { get; set; } = string.Empty; // English

    [Required]
    [StringLength(200)]
    public string NameIt { get; set; } = string.Empty; // Italian

    [StringLength(1000)]
    public string? DescriptionSq { get; set; }

    [StringLength(1000)]
    public string? DescriptionEn { get; set; }

    [StringLength(1000)]
    public string? DescriptionIt { get; set; }

    [Range(0, 999999)]
    public decimal Price { get; set; }

    [Range(1, 480)]
    public int DurationMinutes { get; set; } = 30;

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public ICollection<DoctorService> DoctorServices { get; set; } = new List<DoctorService>();
    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}
