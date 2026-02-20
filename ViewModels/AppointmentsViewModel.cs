using hospital_managment.Models;
using hospital_managment.Services;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace hospital_managment.ViewModels
{
    public class AppointmentsViewModel : BaseViewModel
    {
        private readonly ApiService  _api;
        private readonly AuthService _auth;

        public ObservableCollection<Appointment> Appointments { get; } = new();

        public bool IsAdmin   => _auth.CurrentRole == "Admin";
        public bool IsDoctor  => _auth.CurrentRole == "Doctor";
        public bool IsPatient => !IsAdmin && !IsDoctor;

        public ICommand LoadCommand         { get; }
        public ICommand BookCommand         { get; }
        public ICommand CancelCommand       { get; }
        public ICommand ConfirmCommand      { get; }
        public ICommand CompleteCommand     { get; }
        public ICommand DeleteCommand       { get; }
        public ICommand EditCommand         { get; }
        public ICommand GoToReviewCommand   { get; }

        public AppointmentsViewModel(ApiService api, AuthService auth)
        {
            _api  = api;
            _auth = auth;
            Title = "Appointments";

            LoadCommand       = new Command(async () => await LoadAsync());
            BookCommand       = new Command(async () => await Shell.Current.GoToAsync("BookAppointmentPage"));
            CancelCommand     = new Command<Appointment>(async a => await CancelAsync(a));
            ConfirmCommand    = new Command<Appointment>(async a => await ChangeStatusAsync(a, AppointmentStatus.Confirmed));
            CompleteCommand   = new Command<Appointment>(async a => await ChangeStatusAsync(a, AppointmentStatus.Completed));
            DeleteCommand     = new Command<Appointment>(async a => await DeleteAsync(a));
            EditCommand       = new Command<Appointment>(async a =>
                await Shell.Current.GoToAsync($"AdminAppointmentFormPage?appointmentId={a.Id}"));
            GoToReviewCommand = new Command<Appointment>(async a =>
                await Shell.Current.GoToAsync($"ReviewFormPage?appointmentId={a.Id}"));
        }

        public async Task LoadAsync()
        {
            IsBusy = true;
            ErrorMessage = null;
            try
            {
                var list = await _api.GetAppointmentsAsync();
                Appointments.Clear();
                foreach (var a in list.OrderByDescending(x => x.AppointmentDate))
                    Appointments.Add(a);
            }
            catch (UnauthorizedAccessException) { await HandleUnauthorizedAsync(); }
            catch (Exception ex) { ErrorMessage = ex.Message; }
            finally { IsBusy = false; }
        }

        private async Task CancelAsync(Appointment a)
        {
            if (!a.CanCancel) { await Shell.Current.DisplayAlert("Info", "This appointment cannot be cancelled.", "OK"); return; }
            bool confirm = await Shell.Current.DisplayAlert("Cancel Appointment", "Cancel this appointment?", "Yes", "No");
            if (!confirm) return;

            IsBusy = true;
            try
            {
                await _api.CancelAppointmentAsync(a.Id);
                await LoadAsync();
            }
            catch (UnauthorizedAccessException) { await HandleUnauthorizedAsync(); }
            catch (Exception ex) { ErrorMessage = ex.Message; }
            finally { IsBusy = false; }
        }

        private async Task ChangeStatusAsync(Appointment a, AppointmentStatus newStatus)
        {
            IsBusy = true;
            try
            {
                await _api.ChangeStatusAsync(a.Id, newStatus);
                await LoadAsync();
            }
            catch (UnauthorizedAccessException) { await HandleUnauthorizedAsync(); }
            catch (Exception ex) { ErrorMessage = ex.Message; }
            finally { IsBusy = false; }
        }

        private async Task DeleteAsync(Appointment a)
        {
            bool confirm = await Shell.Current.DisplayAlert("Delete", "Delete this appointment?", "Yes", "No");
            if (!confirm) return;

            IsBusy = true;
            try
            {
                await _api.DeleteAppointmentAsync(a.Id);
                await LoadAsync();
            }
            catch (UnauthorizedAccessException) { await HandleUnauthorizedAsync(); }
            catch (Exception ex) { ErrorMessage = ex.Message; }
            finally { IsBusy = false; }
        }
    }
}
