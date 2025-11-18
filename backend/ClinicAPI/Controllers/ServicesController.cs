using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ClinicAPI.Data;
using ClinicAPI.DTOs;
using ClinicAPI.Models;

namespace ClinicAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ServicesController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public ServicesController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<List<ServiceDto>>> GetAll()
    {
        var services = await _context.Services
            .Where(s => s.IsActive)
            .Select(s => new ServiceDto
            {
                Id = s.Id,
                NameSq = s.NameSq,
                NameEn = s.NameEn,
                NameIt = s.NameIt,
                DescriptionSq = s.DescriptionSq,
                DescriptionEn = s.DescriptionEn,
                DescriptionIt = s.DescriptionIt,
                Price = s.Price,
                DurationMinutes = s.DurationMinutes,
                IsActive = s.IsActive
            })
            .ToListAsync();

        return Ok(services);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ServiceDto>> GetById(int id)
    {
        var service = await _context.Services
            .Where(s => s.Id == id)
            .Select(s => new ServiceDto
            {
                Id = s.Id,
                NameSq = s.NameSq,
                NameEn = s.NameEn,
                NameIt = s.NameIt,
                DescriptionSq = s.DescriptionSq,
                DescriptionEn = s.DescriptionEn,
                DescriptionIt = s.DescriptionIt,
                Price = s.Price,
                DurationMinutes = s.DurationMinutes,
                IsActive = s.IsActive
            })
            .FirstOrDefaultAsync();

        if (service == null)
        {
            return NotFound();
        }

        return Ok(service);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ServiceDto>> Create([FromBody] CreateServiceDto dto)
    {
        var service = new Service
        {
            NameSq = dto.NameSq,
            NameEn = dto.NameEn,
            NameIt = dto.NameIt,
            DescriptionSq = dto.DescriptionSq,
            DescriptionEn = dto.DescriptionEn,
            DescriptionIt = dto.DescriptionIt,
            Price = dto.Price,
            DurationMinutes = dto.DurationMinutes,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        _context.Services.Add(service);
        await _context.SaveChangesAsync();

        return await GetById(service.Id);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ServiceDto>> Update(int id, [FromBody] UpdateServiceDto dto)
    {
        var service = await _context.Services.FindAsync(id);

        if (service == null)
        {
            return NotFound();
        }

        if (dto.NameSq != null) service.NameSq = dto.NameSq;
        if (dto.NameEn != null) service.NameEn = dto.NameEn;
        if (dto.NameIt != null) service.NameIt = dto.NameIt;
        if (dto.DescriptionSq != null) service.DescriptionSq = dto.DescriptionSq;
        if (dto.DescriptionEn != null) service.DescriptionEn = dto.DescriptionEn;
        if (dto.DescriptionIt != null) service.DescriptionIt = dto.DescriptionIt;
        if (dto.Price.HasValue) service.Price = dto.Price.Value;
        if (dto.DurationMinutes.HasValue) service.DurationMinutes = dto.DurationMinutes.Value;
        if (dto.IsActive.HasValue) service.IsActive = dto.IsActive.Value;

        await _context.SaveChangesAsync();

        return await GetById(id);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> Delete(int id)
    {
        var service = await _context.Services.FindAsync(id);

        if (service == null)
        {
            return NotFound();
        }

        service.IsActive = false;
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
