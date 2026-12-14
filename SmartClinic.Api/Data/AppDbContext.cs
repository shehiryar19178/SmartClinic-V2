using Microsoft.EntityFrameworkCore;
using SmartClinic.Shared.Models;

namespace SmartClinic.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Specialization> Specializations => Set<Specialization>();
    public DbSet<Doctor> Doctors => Set<Doctor>();
    public DbSet<SymptomAssessment> SymptomAssessments => Set<SymptomAssessment>();
    public DbSet<Appointment> Appointments => Set<Appointment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Specialization>().HasData(
            new Specialization { SpecializationId = 1, Name = "General Physician", Description = "Primary care, fever, flu, general checkups" },
            new Specialization { SpecializationId = 2, Name = "Cardiologist", Description = "Heart, chest pain, blood pressure, palpitations" },
            new Specialization { SpecializationId = 3, Name = "ENT Specialist", Description = "Ear, nose, throat, sinus, hearing issues" },
            new Specialization { SpecializationId = 4, Name = "Dermatologist", Description = "Skin rashes, allergies, acne, infections" },
            new Specialization { SpecializationId = 5, Name = "Neurologist", Description = "Severe headaches, migraines, dizziness, nerve pain" }
        );

        modelBuilder.Entity<User>().HasData(
            new User { UserId = 1, FullName = "Ali Ahmed (Test Patient)", Email = "patient@smartclinic.com", PasswordHash = "123456", Role = "Patient" },
            new User { UserId = 2, FullName = "Dr. Sarah Khan", Email = "sarah@smartclinic.com", PasswordHash = "123456", Role = "Doctor" },
            new User { UserId = 3, FullName = "Dr. Tariq Mahmood", Email = "tariq@smartclinic.com", PasswordHash = "123456", Role = "Doctor" },
            new User { UserId = 4, FullName = "Dr. Ayesha Malik", Email = "ayesha@smartclinic.com", PasswordHash = "123456", Role = "Doctor" },
            new User { UserId = 5, FullName = "Dr. Usman Raza", Email = "usman@smartclinic.com", PasswordHash = "123456", Role = "Doctor" },
            new User { UserId = 6, FullName = "Dr. Zainab Bibi", Email = "zainab@smartclinic.com", PasswordHash = "123456", Role = "Doctor" }
        );

        modelBuilder.Entity<Doctor>().HasData(
            new Doctor { DoctorId = 1, UserId = 2, SpecializationId = 1, AvailableDays = "Mon-Sat", TimeSlot = "09:00 AM - 03:00 PM", IsActive = true },
            new Doctor { DoctorId = 2, UserId = 3, SpecializationId = 2, AvailableDays = "Mon-Fri", TimeSlot = "11:00 AM - 05:00 PM", IsActive = true },
            new Doctor { DoctorId = 3, UserId = 4, SpecializationId = 3, AvailableDays = "Tue-Sat", TimeSlot = "10:00 AM - 04:00 PM", IsActive = true },
            new Doctor { DoctorId = 4, UserId = 5, SpecializationId = 4, AvailableDays = "Mon-Thu", TimeSlot = "02:00 PM - 08:00 PM", IsActive = true },
            new Doctor { DoctorId = 5, UserId = 6, SpecializationId = 5, AvailableDays = "Wed-Sat", TimeSlot = "12:00 PM - 06:00 PM", IsActive = true }
        );
    }
}
