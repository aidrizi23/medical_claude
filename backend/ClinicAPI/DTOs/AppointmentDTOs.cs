using System.ComponentModel.DataAnnotations;

namespace ClinicAPI.DTOs;

public class AppointmentDto
{
    public int Id { get; set; }
    public int PatientId { get; set; }
    public string PatientName { get; set; } = string.Empty;
    public string PatientEmail { get; set; } = string.Empty;
    public string PatientPhone { get; set; } = string.Empty;
    public int DoctorId { get; set; }
    public string DoctorName { get; set; } = string.Empty;
    public string DoctorSpecialization { get; set; } = string.Empty;
    public int ServiceId { get; set; }
    public string ServiceName { get; set; } = string.Empty;
    public DateTime AppointmentDate { get; set; }
    public TimeSpan AppointmentTime { get; set; }
    public int DurationMinutes { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreateAppointmentDto
{
    [Required]
    public int DoctorId { get; set; }

    [Required]
    public int ServiceId { get; set; }

    [Required]
    public DateTime AppointmentDate { get; set; }

    [Required]
    public TimeSpan AppointmentTime { get; set; }

    public string? Notes { get; set; }
}

public class UpdateAppointmentStatusDto
{
    [Required]
    [StringLength(20)]
    public string Status { get; set; } = string.Empty;

    public string? CancellationReason { get; set; }
}

public class AvailableSlotDto
{
    public DateTime Date { get; set; }
    public TimeSpan Time { get; set; }
    public bool IsAvailable { get; set; }
}
