using ClinicAPI.DTOs;

namespace ClinicAPI.Services;

public interface IEmailService
{
    Task SendAppointmentConfirmation(AppointmentDto appointment);
    Task SendAppointmentReminder(AppointmentDto appointment);
    Task SendAppointmentCancellation(AppointmentDto appointment, string reason);
}
