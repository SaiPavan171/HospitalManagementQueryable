using System.ComponentModel.DataAnnotations;

namespace HospitalManagementQueryable.DataAccess.Entities
{
    public class Appointment
    {
        [Key]
        public int Id { get; set; } 
        [Required]
        public DateTime? Date { get; set; }
        [Required]
        [StringLength(500,MinimumLength =10,ErrorMessage ="String Length Must be in 10-500")]
        public string? Description { get; set; }
        [Required]
        public string? Status { get; set; }
        [Required]
        public bool IsResolved { get; set; }
        [Required]
        [StringLength(500, MinimumLength = 10, ErrorMessage = "String Length Must be in 10-500")]
        public string? ResolutionNotes { get; set; }
        [Required]
        public DateTime? CheckInAt { get; set; }
        [Required]
        public DateTime? StartedAt { get; set; }
        [Required]
        public DateTime? CompletedAt { get; set; }
        [Required]
        [RegularExpression(@"^[1-5]{1}$")]
        public int FeedbackRating { get; set; }
        [Required]
        public DateTime? CreatedAt { get; set; }
        [Required]
        public DateTime? UpdatedAt { get; set; }


        public int PatientId { get; set; }
        public Patient? Patient { get; set; }


        public int DoctorId { get; set; }
        public Doctor? Doctor { get; set; }
    }
}
