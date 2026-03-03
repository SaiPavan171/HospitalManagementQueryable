using HospitalManagementQueryable.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementQueryable.DataAccess.Context
{
    public class AppDbContext: DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Doctor>()
                .HasData(
                new Doctor { Id=1,Name= "Dr.Ananya Rao" ,Specialization= "Cardiology",ExperienceYears=12,MaxDailyAppointments=15,ClinicLocation= "MG Road, Bengaluru",CreatedAt=DateTime.Today,UpdatedAt=DateTime.Today },
                new Doctor { Id=2,Name= "Dr. Vikram Sharma", Specialization= "Orthopedics", ExperienceYears=8,MaxDailyAppointments=10,ClinicLocation= "Indiranagar, Bengaluru", CreatedAt=DateTime.Today,UpdatedAt=DateTime.Today }
                );
            modelBuilder.Entity<Patient>()
                .HasData(
                new Patient { Id=1,FirstName="Rohan",LastName="Mehta",Email="rohan.mehta@example.com",Phone="987654321",CreatedAt=DateTime.Today,UpdatedAt=DateTime.Today,IsActive=true,DoctorId=1},
                new Patient { Id=2,FirstName= "Priya", LastName= "Nair", Email= "priya.nair@example.com", Phone="917654321",CreatedAt=DateTime.Today,UpdatedAt=DateTime.Today,IsActive=true,DoctorId=1}
                
                );
            modelBuilder.Entity<Appointment>()
                .HasData(
                new Appointment {Id=1,Date=DateTime.Today,Description= "Routine heart check-up and ECG",StartedAt=DateTime.Today,CompletedAt=DateTime.Today,Status= "Scheduled",IsResolved=false,ResolutionNotes= "Pending consultation",CheckInAt=DateTime.Today,FeedbackRating=0,CreatedAt=DateTime.Today,UpdatedAt=DateTime.Today,PatientId=1,DoctorId=1 },
                new Appointment {Id=2,Date=DateTime.Today,Description= "Follow-up for knee pain treatment", StartedAt = DateTime.Today, CompletedAt = DateTime.Today, Status = "Scheduled",IsResolved=false,ResolutionNotes= "Pending consultation",CheckInAt=DateTime.Today,FeedbackRating=0,CreatedAt=DateTime.Today,UpdatedAt=DateTime.Today,PatientId=2,DoctorId=2 }
                );
            //one patient -> Many oppoint
            modelBuilder.Entity<Appointment>()
                .HasOne(a=>a.Patient)
                .WithMany(a=>a.Appointments)
                .HasForeignKey(a=>a.PatientId)
                .OnDelete(DeleteBehavior.Restrict);     
            //one doctor -> Many patients
            modelBuilder.Entity<Patient>()
                .HasOne(a=>a.Doctor)
                .WithMany(a=>a.Patients)
                .HasForeignKey(a=>a.DoctorId)
                .OnDelete(DeleteBehavior.Restrict);
            //one doctor -> Many Oppointments
            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.Doctor)
                .WithMany(a => a.Appointments)
                .HasForeignKey(a => a.DoctorId)
                .OnDelete(DeleteBehavior.Cascade);
        }
        
    }
}
