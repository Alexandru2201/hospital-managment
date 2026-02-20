using System.ComponentModel.DataAnnotations;

namespace hospital_managment.Models
{
    public class Department
    {
        [SQLite.PrimaryKey, SQLite.AutoIncrement]
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required.")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Name must be 3–50 characters.")]
        public string Name { get; set; } = string.Empty;
    }
}
