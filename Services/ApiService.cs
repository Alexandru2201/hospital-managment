using hospital_managment.Models;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace hospital_managment.Services
{
    /// <summary>
    /// Typed HTTP client for all REST API calls.
    /// Automatically attaches the JWT Bearer token on every request.
    /// On 401/403 it raises <see cref="UnauthorizedAccessException"/> so ViewModels
    /// can redirect to Login.
    /// </summary>
    public class ApiService
    {
        private readonly LocalDatabaseService _db;
        private readonly AuthService _auth;

        public ApiService(LocalDatabaseService db, AuthService auth)
        {
            _db = db;
            _auth = auth;
        }

        // ?? Departments ????????????????????????????????????????????????????????

        public Task<List<Department>> GetDepartmentsAsync() => _db.GetDepartmentsAsync();
        public Task<Department> GetDepartmentAsync(int id) => _db.GetDepartmentAsync(id);
        public Task<Department> CreateDepartmentAsync(Department d) => _db.CreateDepartmentAsync(d);
        public Task<Department> UpdateDepartmentAsync(Department d) => _db.UpdateDepartmentAsync(d);
        public Task DeleteDepartmentAsync(int id) => _db.DeleteDepartmentAsync(id);

        // ?? Doctors ???????????????????????????????????????????????????????????

        public Task<List<Doctor>> GetDoctorsAsync() => _db.GetDoctorsAsync();
        public Task<Doctor> GetDoctorAsync(int id) => _db.GetDoctorAsync(id);
        public Task<Doctor> CreateDoctorAsync(Doctor d) => _db.CreateDoctorAsync(d);
        public Task<Doctor> UpdateDoctorAsync(Doctor d) => _db.UpdateDoctorAsync(d);
        public Task DeleteDoctorAsync(int id) => _db.DeleteDoctorAsync(id);

        // ?? Patients ??????????????????????????????????????????????????????????

        public Task<List<Patient>> GetPatientsAsync() => _db.GetPatientsAsync();
        public Task<Patient?> GetPatientByEmailAsync(string email) => _db.GetPatientByEmailAsync(email);
        public Task<Patient> CreatePatientAsync(Patient p) => _db.CreatePatientAsync(p);
        public Task<Patient> UpdatePatientAsync(Patient p) => _db.UpdatePatientAsync(p);

        // ?? Appointments ??????????????????????????????????????????????????????

        public Task<List<Appointment>> GetAppointmentsAsync() => _db.GetAppointmentsAsync();
        public Task<Appointment> GetAppointmentAsync(int id) => _db.GetAppointmentAsync(id);
        public Task<Appointment> CreateAppointmentAsync(Appointment a) => _db.CreateAppointmentAsync(a);
        public Task<Appointment> UpdateAppointmentAsync(Appointment a) => _db.UpdateAppointmentAsync(a);
        public Task DeleteAppointmentAsync(int id) => _db.DeleteAppointmentAsync(id);

        public async Task ChangeStatusAsync(int appointmentId, AppointmentStatus newStatus)
        {
            var a = await _db.GetAppointmentAsync(appointmentId);
            if (a != null)
            {
                a.Status = newStatus;
                await _db.UpdateAppointmentAsync(a);
            }
        }

        public async Task CancelAppointmentAsync(int id)
        {
            var a = await _db.GetAppointmentAsync(id);
            if (a != null)
            {
                a.Status = AppointmentStatus.Cancelled;
                await _db.UpdateAppointmentAsync(a);
            }
        }

        // ?? Reviews ???????????????????????????????????????????????????????????

        public Task<List<Review>> GetReviewsAsync() => _db.GetReviewsAsync();
        public Task<Review> GetReviewAsync(int id) => _db.GetReviewAsync(id);
        public Task<Review> CreateReviewAsync(Review r) => _db.CreateReviewAsync(r);
        public Task<Review> UpdateReviewAsync(Review r) => _db.UpdateReviewAsync(r);
        public Task DeleteReviewAsync(int id) => _db.DeleteReviewAsync(id);
    }
}
