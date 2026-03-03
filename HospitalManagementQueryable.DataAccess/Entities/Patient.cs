using System.ComponentModel.DataAnnotations;

namespace HospitalManagementQueryable.DataAccess.Entities
{
    public class Patient
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [StringLength(50,MinimumLength =4,ErrorMessage ="String Length must be in 4 to 50")]
        public string? FirstName { get; set; }
        [Required]
        [StringLength(50, MinimumLength = 4, ErrorMessage = "String Length must be in 4 to 50")]
        public string? LastName { get; set; }
        [Required,EmailAddress]
        [RegularExpression(@"^[a-zA-Z0-9.%_+-]+@[a-zA-Z0-9.]+\.[a-z]{2,}$")]
        public string? Email { get; set; }
        [Required]
        [RegularExpression(@"^[6-9]{1}[0-9]{7}$")]
        public string? Phone {  get; set; }
        [Required]
        public DateTime? CreatedAt { get; set; }
        [Required]
        public DateTime? UpdatedAt { get; set; }
        [Required]
        public bool IsActive { get; set; }


        public int DoctorId { get; set; }
        public Doctor? Doctor { get; set; }


        public IList<Appointment> Appointments { get; set; } = new List<Appointment>();
    }
}
