using Microsoft.EntityFrameworkCore;
using ClinicAPI.Data;
using ClinicAPI.DTOs;
using ClinicAPI.Models;

namespace ClinicAPI.Services;

public class BookingService : IBookingService
{
    private readonly ApplicationDbContext _context;
    private readonly IEmailService _emailService;

    public BookingService(ApplicationDbContext context, IEmailService emailService)
    {
        _context = context;
        _emailService = emailService;
    }

    public async Task<List<AvailableSlotDto>> GetAvailableSlots(int doctorId, int serviceId, DateTime date)
    {
        var slots = new List<AvailableSlotDto>();

        // Get doctor's schedule for this day
        var dayOfWeek = (int)date.DayOfWeek;
        var schedule = await _context.DoctorSchedules
            .FirstOrDefaultAsync(s => s.DoctorId == doctorId && s.DayOfWeek == dayOfWeek && s.IsAvailable);

        if (schedule == null)
        {
            return slots;
        }

        // Get service duration
        var service = await _context.Services.FindAsync(serviceId);
        if (service == null)
        {
            return slots;
        }

        var slotDuration = service.DurationMinutes;
        var currentTime = schedule.StartTime;

        // Generate slots
        while (currentTime.Add(TimeSpan.FromMinutes(slotDuration)) <= schedule.EndTime)
        {
            var isAvailable = await IsSlotAvailable(doctorId, date, currentTime, slotDuration);

            slots.Add(new AvailableSlotDto
            {
                Date = date,
                Time = currentTime,
                IsAvailable = isAvailable
            });

            currentTime = currentTime.Add(TimeSpan.FromMinutes(slotDuration));
        }

        return slots;
    }

    public async Task<AppointmentDto?> CreateAppointment(int patientId, CreateAppointmentDto dto)
    {
        // Get service to determine duration
        var service = await _context.Services.FindAsync(dto.ServiceId);
        if (service == null)
        {
            return null;
        }

        // Check if slot is available
        var isAvailable = await IsSlotAvailable(
            dto.DoctorId,
            dto.AppointmentDate,
            dto.AppointmentTime,
            service.DurationMinutes
        );

        if (!isAvailable)
        {
            return null;
        }

        // Create appointment
        var appointment = new Appointment
        {
            PatientId = patientId,
            DoctorId = dto.DoctorId,
            ServiceId = dto.ServiceId,
            AppointmentDate = dto.AppointmentDate,
            AppointmentTime = dto.AppointmentTime,
            DurationMinutes = service.DurationMinutes,
            Status = "Confirmed",
            Notes = dto.Notes,
            CreatedAt = DateTime.UtcNow
        };

        _context.Appointments.Add(appointment);
        await _context.SaveChangesAsync();

        // Get full appointment details for response
        var appointmentDto = await _context.Appointments
            .Where(a => a.Id == appointment.Id)
            .Select(a => new AppointmentDto
            {
                Id = a.Id,
                PatientId = a.PatientId,
                PatientName = $"{a.Patient.FirstName} {a.Patient.LastName}",
                PatientEmail = a.Patient.Email,
                PatientPhone = a.Patient.PhoneNumber,
                DoctorId = a.DoctorId,
                DoctorName = $"{a.Doctor.User.FirstName} {a.Doctor.User.LastName}",
                DoctorSpecialization = a.Doctor.Specialization,
                ServiceId = a.ServiceId,
                ServiceName = a.Service.NameSq,
                AppointmentDate = a.AppointmentDate,
                AppointmentTime = a.AppointmentTime,
                DurationMinutes = a.DurationMinutes,
                Status = a.Status,
                Notes = a.Notes,
                CreatedAt = a.CreatedAt
            })
            .FirstOrDefaultAsync();

        // Send confirmation email
        if (appointmentDto != null)
        {
            await _emailService.SendAppointmentConfirmation(appointmentDto);
        }

        return appointmentDto;
    }

    public async Task<bool> IsSlotAvailable(
        int doctorId,
        DateTime date,
        TimeSpan time,
        int durationMinutes,
        int? excludeAppointmentId = null)
    {
        var requestedStart = time;
        var requestedEnd = time.Add(TimeSpan.FromMinutes(durationMinutes));

        // Check for overlapping appointments
        var query = _context.Appointments
            .Where(a => a.DoctorId == doctorId &&
                       a.AppointmentDate.Date == date.Date &&
                       a.Status != "Cancelled");

        if (excludeAppointmentId.HasValue)
        {
            query = query.Where(a => a.Id != excludeAppointmentId.Value);
        }

        var existingAppointments = await query.ToListAsync();

        foreach (var appt in existingAppointments)
        {
            var apptStart = appt.AppointmentTime;
            var apptEnd = appt.AppointmentTime.Add(TimeSpan.FromMinutes(appt.DurationMinutes));

            // Check for overlap
            if (requestedStart < apptEnd && requestedEnd > apptStart)
            {
                return false;
            }
        }

        return true;
    }
}
