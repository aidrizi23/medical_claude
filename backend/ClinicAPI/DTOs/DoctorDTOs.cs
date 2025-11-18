using System.ComponentModel.DataAnnotations;

namespace ClinicAPI.DTOs;

public class DoctorDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Specialization { get; set; } = string.Empty;
    public string? Biography { get; set; }
    public string? Education { get; set; }
    public int YearsOfExperience { get; set; }
    public string? ImageUrl { get; set; }
    public bool IsAvailable { get; set; }
    public List<ServiceDto> Services { get; set; } = new();
    public List<DoctorScheduleDto> Schedules { get; set; } = new();
}

public class CreateDoctorDto
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    public string LastName { get; set; } = string.Empty;

    [Required]
    [Phone]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required]
    [MinLength(6)]
    public string Password { get; set; } = string.Empty;

    [Required]
    public string Specialization { get; set; } = string.Empty;

    public string? Biography { get; set; }
    public string? Education { get; set; }
    public int YearsOfExperience { get; set; }
    public string? LicenseNumber { get; set; }
    public string? ImageUrl { get; set; }
    public List<int> ServiceIds { get; set; } = new();
}

public class UpdateDoctorDto
{
    public string? Specialization { get; set; }
    public string? Biography { get; set; }
    public string? Education { get; set; }
    public int? YearsOfExperience { get; set; }
    public string? ImageUrl { get; set; }
    public bool? IsAvailable { get; set; }
    public List<int>? ServiceIds { get; set; }
}

public class DoctorScheduleDto
{
    public int Id { get; set; }
    public int DoctorId { get; set; }
    public int DayOfWeek { get; set; }
    public string DayName { get; set; } = string.Empty;
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public bool IsAvailable { get; set; }
}

public class CreateDoctorScheduleDto
{
    [Required]
    public int DoctorId { get; set; }

    [Required]
    [Range(0, 6)]
    public int DayOfWeek { get; set; }

    [Required]
    public TimeSpan StartTime { get; set; }

    [Required]
    public TimeSpan EndTime { get; set; }
}
