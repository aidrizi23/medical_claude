using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ClinicAPI.Data;
using ClinicAPI.DTOs;
using ClinicAPI.Models;

namespace ClinicAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DoctorsController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public DoctorsController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<List<DoctorDto>>> GetAll()
    {
        var doctors = await _context.Doctors
            .Include(d => d.User)
            .Include(d => d.DoctorServices)
                .ThenInclude(ds => ds.Service)
            .Include(d => d.Schedules)
            .Where(d => d.IsAvailable)
            .Select(d => new DoctorDto
            {
                Id = d.Id,
                UserId = d.UserId,
                FirstName = d.User.FirstName,
                LastName = d.User.LastName,
                Email = d.User.Email,
                PhoneNumber = d.User.PhoneNumber,
                Specialization = d.Specialization,
                Biography = d.Biography,
                Education = d.Education,
                YearsOfExperience = d.YearsOfExperience,
                ImageUrl = d.ImageUrl,
                IsAvailable = d.IsAvailable,
                Services = d.DoctorServices.Select(ds => new ServiceDto
                {
                    Id = ds.Service.Id,
                    NameSq = ds.Service.NameSq,
                    NameEn = ds.Service.NameEn,
                    NameIt = ds.Service.NameIt,
                    DescriptionSq = ds.Service.DescriptionSq,
                    DescriptionEn = ds.Service.DescriptionEn,
                    DescriptionIt = ds.Service.DescriptionIt,
                    Price = ds.Service.Price,
                    DurationMinutes = ds.Service.DurationMinutes,
                    IsActive = ds.Service.IsActive
                }).ToList(),
                Schedules = d.Schedules.Select(s => new DoctorScheduleDto
                {
                    Id = s.Id,
                    DoctorId = s.DoctorId,
                    DayOfWeek = s.DayOfWeek,
                    DayName = ((DayOfWeek)s.DayOfWeek).ToString(),
                    StartTime = s.StartTime,
                    EndTime = s.EndTime,
                    IsAvailable = s.IsAvailable
                }).ToList()
            })
            .ToListAsync();

        return Ok(doctors);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<DoctorDto>> GetById(int id)
    {
        var doctor = await _context.Doctors
            .Include(d => d.User)
            .Include(d => d.DoctorServices)
                .ThenInclude(ds => ds.Service)
            .Include(d => d.Schedules)
            .Where(d => d.Id == id)
            .Select(d => new DoctorDto
            {
                Id = d.Id,
                UserId = d.UserId,
                FirstName = d.User.FirstName,
                LastName = d.User.LastName,
                Email = d.User.Email,
                PhoneNumber = d.User.PhoneNumber,
                Specialization = d.Specialization,
                Biography = d.Biography,
                Education = d.Education,
                YearsOfExperience = d.YearsOfExperience,
                ImageUrl = d.ImageUrl,
                IsAvailable = d.IsAvailable,
                Services = d.DoctorServices.Select(ds => new ServiceDto
                {
                    Id = ds.Service.Id,
                    NameSq = ds.Service.NameSq,
                    NameEn = ds.Service.NameEn,
                    NameIt = ds.Service.NameIt,
                    Price = ds.Service.Price,
                    DurationMinutes = ds.Service.DurationMinutes
                }).ToList(),
                Schedules = d.Schedules.Select(s => new DoctorScheduleDto
                {
                    Id = s.Id,
                    DoctorId = s.DoctorId,
                    DayOfWeek = s.DayOfWeek,
                    DayName = ((DayOfWeek)s.DayOfWeek).ToString(),
                    StartTime = s.StartTime,
                    EndTime = s.EndTime,
                    IsAvailable = s.IsAvailable
                }).ToList()
            })
            .FirstOrDefaultAsync();

        if (doctor == null)
        {
            return NotFound();
        }

        return Ok(doctor);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<DoctorDto>> Create([FromBody] CreateDoctorDto dto)
    {
        // Check if user with email exists
        if (await _context.Users.AnyAsync(u => u.Email == dto.Email))
        {
            return BadRequest(new { message = "User with this email already exists" });
        }

        // Create user for doctor
        var user = new User
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = dto.Email,
            PhoneNumber = dto.PhoneNumber,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            Role = "Doctor",
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        // Create doctor profile
        var doctor = new Doctor
        {
            UserId = user.Id,
            Specialization = dto.Specialization,
            Biography = dto.Biography,
            Education = dto.Education,
            YearsOfExperience = dto.YearsOfExperience,
            LicenseNumber = dto.LicenseNumber,
            ImageUrl = dto.ImageUrl,
            IsAvailable = true,
            CreatedAt = DateTime.UtcNow
        };

        _context.Doctors.Add(doctor);
        await _context.SaveChangesAsync();

        // Assign services
        if (dto.ServiceIds.Any())
        {
            foreach (var serviceId in dto.ServiceIds)
            {
                _context.DoctorServices.Add(new DoctorService
                {
                    DoctorId = doctor.Id,
                    ServiceId = serviceId,
                    IsAvailable = true,
                    CreatedAt = DateTime.UtcNow
                });
            }
            await _context.SaveChangesAsync();
        }

        return await GetById(doctor.Id);
    }

    [HttpPost("{id}/schedules")]
    [Authorize(Roles = "Admin,Doctor")]
    public async Task<ActionResult> CreateSchedule(int id, [FromBody] CreateDoctorScheduleDto dto)
    {
        if (id != dto.DoctorId)
        {
            return BadRequest(new { message = "Doctor ID mismatch" });
        }

        var schedule = new DoctorSchedule
        {
            DoctorId = dto.DoctorId,
            DayOfWeek = dto.DayOfWeek,
            StartTime = dto.StartTime,
            EndTime = dto.EndTime,
            IsAvailable = true,
            CreatedAt = DateTime.UtcNow
        };

        _context.DoctorSchedules.Add(schedule);
        await _context.SaveChangesAsync();

        return Ok(schedule);
    }
}
