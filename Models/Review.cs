using System.ComponentModel.DataAnnotations;

namespace hospital_managment.Models
{
    public class Review
    {
        [SQLite.PrimaryKey, SQLite.AutoIncrement]
        public int Id { get; set; }

        [Required]
        [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5.")]
        public int Rating { get; set; }

        [StringLength(500, ErrorMessage = "Comment can be at most 500 characters.")]
        public string? Comment { get; set; }

        [Required]
        public int AppointmentId { get; set; }

        // Populated from API
        public string? PatientName { get; set; }
        public string? DoctorName  { get; set; }
        public DateTime? AppointmentDate { get; set; }
    }
}
