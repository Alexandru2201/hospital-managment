using SQLite;
using hospital_managment.Models;

namespace hospital_managment.Services
{
    public class LocalDatabaseService
    {
        private SQLiteAsyncConnection _db;
        private bool _initialized = false;

        public LocalDatabaseService(string dbPath)
        {
            _db = new SQLiteAsyncConnection(dbPath);
        }

        private async Task InitAsync()
        {
            if (_initialized) return;

            await _db.CreateTableAsync<Department>();
            await _db.CreateTableAsync<Doctor>();
            await _db.CreateTableAsync<Patient>();
            await _db.CreateTableAsync<Appointment>();
            await _db.CreateTableAsync<Review>();

            await SeedDataAsync();
            _initialized = true;
        }

        private async Task SeedDataAsync()
        {
            if (await _db.Table<Department>().CountAsync() == 0)
            {
                await _db.InsertAsync(new Department { Name = "Cardiology" });
                await _db.InsertAsync(new Department { Name = "Neurology" });
                await _db.InsertAsync(new Department { Name = "Pediatrics" });
            }
            if (await _db.Table<Doctor>().CountAsync() == 0)
            {
                await _db.InsertAsync(new Doctor { FullName = "Dr. Smith", Email = "smith@hospital.com", DepartmentId = 1, DepartmentName = "Cardiology" });
                await _db.InsertAsync(new Doctor { FullName = "Dr. Jones", Email = "jones@hospital.com", DepartmentId = 2, DepartmentName = "Neurology" });
            }
        }

        // Departments
        public async Task<List<Department>> GetDepartmentsAsync() { await InitAsync(); return await _db.Table<Department>().ToListAsync(); }
        public async Task<Department> GetDepartmentAsync(int id) { await InitAsync(); return await _db.Table<Department>().FirstOrDefaultAsync(d => d.Id == id); }
        public async Task<Department> CreateDepartmentAsync(Department d) { await InitAsync(); await _db.InsertAsync(d); return d; }
        public async Task<Department> UpdateDepartmentAsync(Department d) { await InitAsync(); await _db.UpdateAsync(d); return d; }
        public async Task<int> DeleteDepartmentAsync(int id) { await InitAsync(); return await _db.DeleteAsync<Department>(id); }

        // Doctors
        public async Task<List<Doctor>> GetDoctorsAsync() { await InitAsync(); return await _db.Table<Doctor>().ToListAsync(); }
        public async Task<Doctor> GetDoctorAsync(int id) { await InitAsync(); return await _db.Table<Doctor>().FirstOrDefaultAsync(d => d.Id == id); }
        public async Task<Doctor> CreateDoctorAsync(Doctor d) { await InitAsync(); await _db.InsertAsync(d); return d; }
        public async Task<Doctor> UpdateDoctorAsync(Doctor d) { await InitAsync(); await _db.UpdateAsync(d); return d; }
        public async Task<int> DeleteDoctorAsync(int id) { await InitAsync(); return await _db.DeleteAsync<Doctor>(id); }

        // Patients
        public async Task<List<Patient>> GetPatientsAsync() { await InitAsync(); return await _db.Table<Patient>().ToListAsync(); }
        public async Task<Patient> GetPatientByEmailAsync(string email) { await InitAsync(); return await _db.Table<Patient>().FirstOrDefaultAsync(p => p.Email == email); }
        public async Task<Patient> CreatePatientAsync(Patient p) { await InitAsync(); await _db.InsertAsync(p); return p; }
        public async Task<Patient> UpdatePatientAsync(Patient p) { await InitAsync(); await _db.UpdateAsync(p); return p; }

        // Appointments
        public async Task<List<Appointment>> GetAppointmentsAsync() { await InitAsync(); return await _db.Table<Appointment>().ToListAsync(); }
        public async Task<Appointment> GetAppointmentAsync(int id) { await InitAsync(); return await _db.Table<Appointment>().FirstOrDefaultAsync(a => a.Id == id); }
        public async Task<Appointment> CreateAppointmentAsync(Appointment a) { await InitAsync(); await _db.InsertAsync(a); return a; }
        public async Task<Appointment> UpdateAppointmentAsync(Appointment a) { await InitAsync(); await _db.UpdateAsync(a); return a; }
        public async Task<int> DeleteAppointmentAsync(int id) { await InitAsync(); return await _db.DeleteAsync<Appointment>(id); }

        // Reviews
        public async Task<List<Review>> GetReviewsAsync() { await InitAsync(); return await _db.Table<Review>().ToListAsync(); }
        public async Task<Review> GetReviewAsync(int id) { await InitAsync(); return await _db.Table<Review>().FirstOrDefaultAsync(r => r.Id == id); }
        public async Task<Review> CreateReviewAsync(Review r) { await InitAsync(); await _db.InsertAsync(r); return r; }
        public async Task<Review> UpdateReviewAsync(Review r) { await InitAsync(); await _db.UpdateAsync(r); return r; }
        public async Task<int> DeleteReviewAsync(int id) { await InitAsync(); return await _db.DeleteAsync<Review>(id); }
    }
}