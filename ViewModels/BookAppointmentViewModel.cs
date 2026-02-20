using hospital_managment.Models;
using hospital_managment.Services;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace hospital_managment.ViewModels
{
    /// <summary>
    /// Handles the "Book Appointment" flow for Patient role,
    /// and Admin's new-appointment form (with patient picker).
    /// </summary>
    [QueryProperty(nameof(AppointmentId), "appointmentId")]
    public class BookAppointmentViewModel : BaseViewModel
    {
        private readonly ApiService  _api;
        private readonly AuthService _auth;

        public ObservableCollection<Doctor>  Doctors  { get; } = new();
        public ObservableCollection<Patient> Patients { get; } = new();

        private int      _appointmentId;
        private Doctor?  _selectedDoctor;
        private Patient? _selectedPatient;
        private DateTime _appointmentDate = DateTime.Today.AddDays(1);
        private TimeSpan _appointmentTime = new TimeSpan(9, 0, 0);

        public int      AppointmentId    { get => _appointmentId;    set { SetProperty(ref _appointmentId, value); _ = LoadForEditAsync(); } }
        public Doctor?  SelectedDoctor   { get => _selectedDoctor;   set => SetProperty(ref _selectedDoctor, value); }
        public Patient? SelectedPatient  { get => _selectedPatient;  set => SetProperty(ref _selectedPatient, value); }
        public DateTime AppointmentDate  { get => _appointmentDate;  set => SetProperty(ref _appointmentDate, value); }
        public TimeSpan AppointmentTime  { get => _appointmentTime;  set => SetProperty(ref _appointmentTime, value); }

        public bool IsAdmin        => _auth.CurrentRole == "Admin";
        public bool ShowPatientPicker => IsAdmin;
        public string FormTitle   => AppointmentId == 0 ? "Book Appointment" : "Edit Appointment";

        public ICommand LoadCommand  { get; }
        public ICommand SaveCommand  { get; }
        public ICommand CancelCommand { get; }

        public BookAppointmentViewModel(ApiService api, AuthService auth)
        {
            _api  = api;
            _auth = auth;
            Title = "Book Appointment";

            LoadCommand   = new Command(async () => await LoadPickersAsync());
            SaveCommand   = new Command(async () => await SaveAsync(), () => IsNotBusy);
            CancelCommand = new Command(async () => await Shell.Current.GoToAsync(".."));
        }

        public async Task LoadPickersAsync()
        {
            IsBusy = true;
            ErrorMessage = null;
            try
            {
                var doctors = await _api.GetDoctorsAsync();
                Doctors.Clear();
                foreach (var d in doctors) Doctors.Add(d);

                if (IsAdmin)
                {
                    var patients = await _api.GetPatientsAsync();
                    Patients.Clear();
                    foreach (var p in patients) Patients.Add(p);
                }
            }
            catch (UnauthorizedAccessException) { await HandleUnauthorizedAsync(); }
            catch (Exception ex) { ErrorMessage = ex.Message; }
            finally { IsBusy = false; }
        }

        private async Task LoadForEditAsync()
        {
            if (AppointmentId == 0) return;
            try
            {
                await LoadPickersAsync();
                var a = await _api.GetAppointmentAsync(AppointmentId);
                SelectedDoctor  = Doctors.FirstOrDefault(d => d.Id == a.DoctorId);
                SelectedPatient = Patients.FirstOrDefault(p => p.Id == a.PatientId);
                AppointmentDate = a.AppointmentDate.Date;
                AppointmentTime = a.AppointmentDate.TimeOfDay;
            }
            catch { /* fall through */ }
        }

        private async Task SaveAsync()
        {
            ErrorMessage = null;

            // ?? Client-side business rule validation ?????????????????????????
            if (SelectedDoctor is null) { ErrorMessage = "Please select a doctor.";         return; }

            var combined = AppointmentDate.Date + AppointmentTime;

            if (AppointmentId == 0 && combined <= DateTime.Now)
            { ErrorMessage = "Cannot book in the past."; return; }

            if (combined.DayOfWeek == DayOfWeek.Saturday || combined.DayOfWeek == DayOfWeek.Sunday)
            { ErrorMessage = "Clinic is closed on weekends."; return; }

            if (combined.Hour < 9 || combined.Hour >= 17)
            { ErrorMessage = "Working hours are 09:00–16:59."; return; }

            IsBusy = true;
            try
            {
                int patientId;
                if (IsAdmin)
                {
                    if (SelectedPatient is null) { ErrorMessage = "Please select a patient."; return; }
                    patientId = SelectedPatient.Id;
                }
                else
                {
                    // Resolve patient from current user email
                    var patient = await _api.GetPatientByEmailAsync(_auth.CurrentEmail!);
                    if (patient is null)
                    {
                        // Auto-create minimal profile
                        patient = await _api.CreatePatientAsync(new Patient
                        {
                            FullName    = _auth.CurrentEmail!,
                            Email       = _auth.CurrentEmail!,
                            PhoneNumber = "-",
                            CNP         = "-"
                        });
                    }
                    patientId = patient.Id;
                }

                var appointment = new Appointment
                {
                    Id              = AppointmentId,
                    DoctorId        = SelectedDoctor.Id,
                    PatientId       = patientId,
                    AppointmentDate = combined,
                    Status          = AppointmentStatus.Pending
                };

                if (AppointmentId == 0) await _api.CreateAppointmentAsync(appointment);
                else                    await _api.UpdateAppointmentAsync(appointment);

                await Shell.Current.GoToAsync("..");
            }
            catch (UnauthorizedAccessException) { await HandleUnauthorizedAsync(); }
            catch (Exception ex) { ErrorMessage = ex.Message; }
            finally { IsBusy = false; }
        }
    }
}
