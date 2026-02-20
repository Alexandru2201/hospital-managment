using System.ComponentModel.DataAnnotations;

namespace hospital_managment.Models
{
    public class Patient
    {
        [SQLite.PrimaryKey, SQLite.AutoIncrement]
        public int Id { get; set; }

        [Required(ErrorMessage = "Full name is required.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Full name must be 3–100 characters.")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Must be a valid email.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone number is required.")]
        [StringLength(15, MinimumLength = 10, ErrorMessage = "Phone number must be 10–15 characters.")]
        [Phone(ErrorMessage = "Must be a valid phone number.")]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "CNP is required.")]
        [StringLength(13, MinimumLength = 13, ErrorMessage = "CNP must be exactly 13 digits.")]
        [RegularExpression(@"^\d{13}$", ErrorMessage = "CNP must be exactly 13 digits.")]
        public string CNP { get; set; } = string.Empty;
    }
}
