using ClinicAPI.DTOs;

namespace ClinicAPI.Services;

public interface IBookingService
{
    Task<List<AvailableSlotDto>> GetAvailableSlots(int doctorId, int serviceId, DateTime date);
    Task<AppointmentDto?> CreateAppointment(int patientId, CreateAppointmentDto dto);
    Task<bool> IsSlotAvailable(int doctorId, DateTime date, TimeSpan time, int durationMinutes, int? excludeAppointmentId = null);
}
