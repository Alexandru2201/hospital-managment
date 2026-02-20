using System.ComponentModel.DataAnnotations;

namespace hospital_managment.Models
{
    public enum AppointmentStatus
    {
        Pending = 0,
        Confirmed = 1,
        Completed = 2,
        Cancelled = 3
    }

    public class Appointment
    {
        [SQLite.PrimaryKey, SQLite.AutoIncrement]
        public int Id { get; set; }

        [Required(ErrorMessage = "Appointment date is required.")]
        public DateTime AppointmentDate { get; set; }

        public AppointmentStatus Status { get; set; } = AppointmentStatus.Pending;

        [Required]
        public int DoctorId { get; set; }
        public string? DoctorName { get; set; }

        [Required]
        public int PatientId { get; set; }
        public string? PatientName { get; set; }

        [SQLite.Ignore]
        public Review? Review { get; set; }

        // UI helpers
        public string StatusLabel => Status switch
        {
            AppointmentStatus.Pending   => "Pending",
            AppointmentStatus.Confirmed => "Confirmed",
            AppointmentStatus.Completed => "Completed",
            AppointmentStatus.Cancelled => "Cancelled",
            _ => "Unknown"
        };

        public string StatusColor => Status switch
        {
            AppointmentStatus.Pending   => "#FFC107",
            AppointmentStatus.Confirmed => "#0D6EFD",
            AppointmentStatus.Completed => "#198754",
            AppointmentStatus.Cancelled => "#DC3545",
            _ => "#6C757D"
        };

        public bool CanCancel =>
            Status != AppointmentStatus.Cancelled &&
            Status != AppointmentStatus.Completed &&
            AppointmentDate > DateTime.Now;

        public bool CanConfirm   => Status == AppointmentStatus.Pending;
        public bool CanComplete  => Status == AppointmentStatus.Confirmed;
        public bool HasReview    => Review != null;
        public bool CanReview    => Status == AppointmentStatus.Completed && !HasReview;
    }
}
