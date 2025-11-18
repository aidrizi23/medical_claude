using Microsoft.EntityFrameworkCore;
using ClinicAPI.Models;

namespace ClinicAPI.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Doctor> Doctors { get; set; }
    public DbSet<Service> Services { get; set; }
    public DbSet<DoctorService> DoctorServices { get; set; }
    public DbSet<DoctorSchedule> DoctorSchedules { get; set; }
    public DbSet<Appointment> Appointments { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // User configuration
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();

        // Doctor configuration
        modelBuilder.Entity<Doctor>()
            .HasOne(d => d.User)
            .WithMany()
            .HasForeignKey(d => d.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // DoctorService configuration
        modelBuilder.Entity<DoctorService>()
            .HasOne(ds => ds.Doctor)
            .WithMany(d => d.DoctorServices)
            .HasForeignKey(ds => ds.DoctorId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<DoctorService>()
            .HasOne(ds => ds.Service)
            .WithMany(s => s.DoctorServices)
            .HasForeignKey(ds => ds.ServiceId)
            .OnDelete(DeleteBehavior.Cascade);

        // DoctorSchedule configuration
        modelBuilder.Entity<DoctorSchedule>()
            .HasOne(ds => ds.Doctor)
            .WithMany(d => d.Schedules)
            .HasForeignKey(ds => ds.DoctorId)
            .OnDelete(DeleteBehavior.Cascade);

        // Appointment configuration
        modelBuilder.Entity<Appointment>()
            .HasOne(a => a.Patient)
            .WithMany(u => u.Appointments)
            .HasForeignKey(a => a.PatientId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Appointment>()
            .HasOne(a => a.Doctor)
            .WithMany(d => d.Appointments)
            .HasForeignKey(a => a.DoctorId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Appointment>()
            .HasOne(a => a.Service)
            .WithMany(s => s.Appointments)
            .HasForeignKey(a => a.ServiceId)
            .OnDelete(DeleteBehavior.Restrict);

        // Seed data
        SeedData(modelBuilder);
    }

    private void SeedData(ModelBuilder modelBuilder)
    {
        // Seed admin user
        modelBuilder.Entity<User>().HasData(
            new User
            {
                Id = 1,
                FirstName = "Admin",
                LastName = "User",
                Email = "admin@clinic.com",
                PhoneNumber = "+355691234567",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!"),
                Role = "Admin",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            }
        );

        // Seed some services
        modelBuilder.Entity<Service>().HasData(
            new Service
            {
                Id = 1,
                NameSq = "Konsultë e Përgjithshme",
                NameEn = "General Consultation",
                NameIt = "Consultazione Generale",
                DescriptionSq = "Konsultë mjekësore e përgjithshme",
                DescriptionEn = "General medical consultation",
                DescriptionIt = "Consultazione medica generale",
                Price = 30.00m,
                DurationMinutes = 30,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new Service
            {
                Id = 2,
                NameSq = "Kardiologji",
                NameEn = "Cardiology",
                NameIt = "Cardiologia",
                DescriptionSq = "Ekzaminim dhe konsultë kardiologjike",
                DescriptionEn = "Cardiology examination and consultation",
                DescriptionIt = "Esame e consultazione cardiologica",
                Price = 50.00m,
                DurationMinutes = 45,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new Service
            {
                Id = 3,
                NameSq = "Dermatologji",
                NameEn = "Dermatology",
                NameIt = "Dermatologia",
                DescriptionSq = "Ekzaminim dhe konsultë dermatologjike",
                DescriptionEn = "Dermatology examination and consultation",
                DescriptionIt = "Esame e consultazione dermatologica",
                Price = 40.00m,
                DurationMinutes = 30,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            }
        );
    }
}
