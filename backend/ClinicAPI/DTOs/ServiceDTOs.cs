using System.ComponentModel.DataAnnotations;

namespace ClinicAPI.DTOs;

public class ServiceDto
{
    public int Id { get; set; }
    public string NameSq { get; set; } = string.Empty;
    public string NameEn { get; set; } = string.Empty;
    public string NameIt { get; set; } = string.Empty;
    public string? DescriptionSq { get; set; }
    public string? DescriptionEn { get; set; }
    public string? DescriptionIt { get; set; }
    public decimal Price { get; set; }
    public int DurationMinutes { get; set; }
    public bool IsActive { get; set; }
}

public class CreateServiceDto
{
    [Required]
    [StringLength(200)]
    public string NameSq { get; set; } = string.Empty;

    [Required]
    [StringLength(200)]
    public string NameEn { get; set; } = string.Empty;

    [Required]
    [StringLength(200)]
    public string NameIt { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? DescriptionSq { get; set; }

    [StringLength(1000)]
    public string? DescriptionEn { get; set; }

    [StringLength(1000)]
    public string? DescriptionIt { get; set; }

    [Required]
    [Range(0, 999999)]
    public decimal Price { get; set; }

    [Required]
    [Range(1, 480)]
    public int DurationMinutes { get; set; }
}

public class UpdateServiceDto
{
    public string? NameSq { get; set; }
    public string? NameEn { get; set; }
    public string? NameIt { get; set; }
    public string? DescriptionSq { get; set; }
    public string? DescriptionEn { get; set; }
    public string? DescriptionIt { get; set; }
    public decimal? Price { get; set; }
    public int? DurationMinutes { get; set; }
    public bool? IsActive { get; set; }
}
