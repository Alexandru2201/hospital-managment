using System.ComponentModel.DataAnnotations;

namespace hospital_managment.Models
{
    public class Doctor
    {
        [SQLite.PrimaryKey, SQLite.AutoIncrement]
        public int Id { get; set; }

        [Required(ErrorMessage = "Full name is required.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Full name must be 3–100 characters.")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Must be a valid email.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Department is required.")]
        public int DepartmentId { get; set; }

        // Populated from the API response
        public string? DepartmentName { get; set; }

        /// <summary>Display string used in Appointment picker.</summary>
        public string DisplayName => $"{FullName} ({DepartmentName ?? DepartmentId.ToString()})";
    }
}
