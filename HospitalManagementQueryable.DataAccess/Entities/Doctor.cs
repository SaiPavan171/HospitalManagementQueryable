using System.ComponentModel.DataAnnotations;

namespace HospitalManagementQueryable.DataAccess.Entities
{
    public class Doctor
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [StringLength(100,MinimumLength =4,ErrorMessage ="String Length must be inn 4 -100")]
        public string? Name { get; set; }
        [Required]
        [StringLength(30,MinimumLength =4,ErrorMessage ="string Length must be in 4-30")]
        public string? Specialization { get; set; }
        [Required]
        [Range(1,int.MaxValue)]
        public int ExperienceYears { get; set; }
        [Required]
        [Range (1,int.MaxValue)]
        public int MaxDailyAppointments { get; set; }
        [Required]
        [StringLength(40,MinimumLength =4,ErrorMessage ="String Length must be in 4-40")]
        public string? ClinicLocation { get; set; }
        [Required]
        public DateTime? CreatedAt { get; set; }
        [Required]
        public DateTime? UpdatedAt { get; set; }




        public IList<Patient> Patients { get; set; }  = new List<Patient>();
        public IList<Appointment> Appointments { get; set; } = new List<Appointment>();
    }
}
