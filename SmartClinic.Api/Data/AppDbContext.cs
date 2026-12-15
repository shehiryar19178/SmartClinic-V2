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
            new Specialization { SpecializationId = 1, Name = "General Physician", Description = "Primary care, common cold, fever, general checkups" },
            new Specialization { SpecializationId = 2, Name = "Cardiologist", Description = "Heart attack, hypertension, chest pain, blood pressure" },
            new Specialization { SpecializationId = 3, Name = "ENT Specialist", Description = "Ear, nose, throat, BPPV vertigo, sinus issues" },
            new Specialization { SpecializationId = 4, Name = "Dermatologist", Description = "Acne, fungal infection, impetigo, psoriasis, drug reaction" },
            new Specialization { SpecializationId = 5, Name = "Neurologist", Description = "Migraine, paralysis (brain hemorrhage), BPPV, nerve pain" },
            new Specialization { SpecializationId = 6, Name = "Allergist / Immunologist", Description = "Allergies, drug reactions, immune system disorders" },
            new Specialization { SpecializationId = 7, Name = "Infectious Disease Specialist", Description = "AIDS, chickenpox, dengue, malaria, typhoid, tuberculosis" },
            new Specialization { SpecializationId = 8, Name = "Pulmonologist", Description = "Bronchial asthma, pneumonia, tuberculosis, lung care" },
            new Specialization { SpecializationId = 9, Name = "Hepatologist", Description = "Hepatitis A/B/C/D/E, alcoholic hepatitis, chronic cholestasis, jaundice" },
            new Specialization { SpecializationId = 10, Name = "Gastroenterologist", Description = "GERD, gastroenteritis, peptic ulcer disease, piles, liver & digestive care" },
            new Specialization { SpecializationId = 11, Name = "Proctologist", Description = "Dimorphic hemorrhoids (piles) and colorectal disorders" },
            new Specialization { SpecializationId = 12, Name = "Vascular Surgeon", Description = "Varicose veins, blood vessels and circulatory surgery" },
            new Specialization { SpecializationId = 13, Name = "Endocrinologist", Description = "Diabetes, hyperthyroidism, hypothyroidism, hypoglycemia" },
            new Specialization { SpecializationId = 14, Name = "Rheumatologist", Description = "Arthritis, osteoarthritis, autoimmune & joint inflammation" },
            new Specialization { SpecializationId = 15, Name = "Orthopedist", Description = "Osteoarthritis, arthritis, cervical spondylosis, bone & spine care" },
            new Specialization { SpecializationId = 16, Name = "Urologist", Description = "Urinary tract infection (UTI), kidney and bladder care" }
        );

        modelBuilder.Entity<User>().HasData(
            new User { UserId = 1, FullName = "Ali Ahmed (Test Patient)", Email = "patient@smartclinic.com", PasswordHash = "123456", Role = "Patient" },
            new User { UserId = 2, FullName = "Dr. Sarah Khan", Email = "sarah@smartclinic.com", PasswordHash = "123456", Role = "Doctor" },
            new User { UserId = 3, FullName = "Dr. Tariq Mahmood", Email = "tariq@smartclinic.com", PasswordHash = "123456", Role = "Doctor" },
            new User { UserId = 4, FullName = "Dr. Ayesha Malik", Email = "ayesha@smartclinic.com", PasswordHash = "123456", Role = "Doctor" },
            new User { UserId = 5, FullName = "Dr. Usman Raza", Email = "usman@smartclinic.com", PasswordHash = "123456", Role = "Doctor" },
            new User { UserId = 6, FullName = "Dr. Zainab Bibi", Email = "zainab@smartclinic.com", PasswordHash = "123456", Role = "Doctor" },
            new User { UserId = 7, FullName = "Dr. Hina Qureshi", Email = "hina@smartclinic.com", PasswordHash = "123456", Role = "Doctor" },
            new User { UserId = 8, FullName = "Dr. Kamran Siddiqui", Email = "kamran@smartclinic.com", PasswordHash = "123456", Role = "Doctor" },
            new User { UserId = 9, FullName = "Dr. Nadia Farooq", Email = "nadia@smartclinic.com", PasswordHash = "123456", Role = "Doctor" },
            new User { UserId = 10, FullName = "Dr. Bilal Chaudhry", Email = "bilal@smartclinic.com", PasswordHash = "123456", Role = "Doctor" },
            new User { UserId = 11, FullName = "Dr. Sana Javed", Email = "sana@smartclinic.com", PasswordHash = "123456", Role = "Doctor" },
            new User { UserId = 12, FullName = "Dr. Hamza Sheikh", Email = "hamza@smartclinic.com", PasswordHash = "123456", Role = "Doctor" },
            new User { UserId = 13, FullName = "Dr. Omar Butt", Email = "omar@smartclinic.com", PasswordHash = "123456", Role = "Doctor" },
            new User { UserId = 14, FullName = "Dr. Mariam Yousaf", Email = "mariam@smartclinic.com", PasswordHash = "123456", Role = "Doctor" },
            new User { UserId = 15, FullName = "Dr. Fawad Anwar", Email = "fawad@smartclinic.com", PasswordHash = "123456", Role = "Doctor" },
            new User { UserId = 16, FullName = "Dr. Salman Mirza", Email = "salman@smartclinic.com", PasswordHash = "123456", Role = "Doctor" },
            new User { UserId = 17, FullName = "Dr. Rabia Hassan", Email = "rabia@smartclinic.com", PasswordHash = "123456", Role = "Doctor" }
        );

        modelBuilder.Entity<Doctor>().HasData(
            new Doctor { DoctorId = 1, UserId = 2, SpecializationId = 1, AvailableDays = "Mon-Sat", TimeSlot = "09:00 AM - 03:00 PM", IsActive = true },
            new Doctor { DoctorId = 2, UserId = 3, SpecializationId = 2, AvailableDays = "Mon-Fri", TimeSlot = "11:00 AM - 05:00 PM", IsActive = true },
            new Doctor { DoctorId = 3, UserId = 4, SpecializationId = 3, AvailableDays = "Tue-Sat", TimeSlot = "10:00 AM - 04:00 PM", IsActive = true },
            new Doctor { DoctorId = 4, UserId = 5, SpecializationId = 4, AvailableDays = "Mon-Thu", TimeSlot = "02:00 PM - 08:00 PM", IsActive = true },
            new Doctor { DoctorId = 5, UserId = 6, SpecializationId = 5, AvailableDays = "Wed-Sat", TimeSlot = "12:00 PM - 06:00 PM", IsActive = true },
            new Doctor { DoctorId = 6, UserId = 7, SpecializationId = 6, AvailableDays = "Mon-Fri", TimeSlot = "10:00 AM - 03:00 PM", IsActive = true },
            new Doctor { DoctorId = 7, UserId = 8, SpecializationId = 7, AvailableDays = "Mon-Sat", TimeSlot = "09:00 AM - 02:00 PM", IsActive = true },
            new Doctor { DoctorId = 8, UserId = 9, SpecializationId = 8, AvailableDays = "Tue-Sat", TimeSlot = "11:00 AM - 04:00 PM", IsActive = true },
            new Doctor { DoctorId = 9, UserId = 10, SpecializationId = 9, AvailableDays = "Mon-Fri", TimeSlot = "01:00 PM - 06:00 PM", IsActive = true },
            new Doctor { DoctorId = 10, UserId = 11, SpecializationId = 10, AvailableDays = "Mon-Sat", TimeSlot = "10:00 AM - 04:00 PM", IsActive = true },
            new Doctor { DoctorId = 11, UserId = 12, SpecializationId = 11, AvailableDays = "Wed-Sat", TimeSlot = "03:00 PM - 08:00 PM", IsActive = true },
            new Doctor { DoctorId = 12, UserId = 13, SpecializationId = 12, AvailableDays = "Mon-Thu", TimeSlot = "09:00 AM - 02:00 PM", IsActive = true },
            new Doctor { DoctorId = 13, UserId = 14, SpecializationId = 13, AvailableDays = "Mon-Fri", TimeSlot = "11:00 AM - 05:00 PM", IsActive = true },
            new Doctor { DoctorId = 14, UserId = 15, SpecializationId = 14, AvailableDays = "Tue-Sat", TimeSlot = "12:00 PM - 05:00 PM", IsActive = true },
            new Doctor { DoctorId = 15, UserId = 16, SpecializationId = 15, AvailableDays = "Mon-Sat", TimeSlot = "02:00 PM - 07:00 PM", IsActive = true },
            new Doctor { DoctorId = 16, UserId = 17, SpecializationId = 16, AvailableDays = "Mon-Fri", TimeSlot = "10:00 AM - 03:00 PM", IsActive = true }
        );
    }
}
