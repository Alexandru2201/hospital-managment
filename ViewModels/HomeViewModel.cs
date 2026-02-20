using hospital_managment.Services;
using System.Windows.Input;

namespace hospital_managment.ViewModels
{
    public class HomeViewModel : BaseViewModel
    {
        private readonly AuthService _auth;

        public string WelcomeMessage => $"Welcome, {_auth.CurrentEmail ?? "User"}";
        public string Role           => _auth.CurrentRole ?? "";

        public bool IsAdmin   => Role == "Admin";
        public bool IsDoctor  => Role == "Doctor";
        public bool IsPatient => Role == "Patient" || (!IsAdmin && !IsDoctor);

        public ICommand GoToDepartmentsCommand  { get; }
        public ICommand GoToDoctorsCommand      { get; }
        public ICommand GoToAppointmentsCommand { get; }
        public ICommand GoToReviewsCommand      { get; }
        public ICommand LogoutCommand           { get; }

        public HomeViewModel(AuthService auth)
        {
            _auth = auth;
            Title = "Home";

            GoToDepartmentsCommand  = new Command(async () => await Shell.Current.GoToAsync("DepartmentsPage"));
            GoToDoctorsCommand      = new Command(async () => await Shell.Current.GoToAsync("DoctorsPage"));
            GoToAppointmentsCommand = new Command(async () => await Shell.Current.GoToAsync("AppointmentsPage"));
            GoToReviewsCommand      = new Command(async () => await Shell.Current.GoToAsync("ReviewsPage"));
            LogoutCommand           = new Command(async () => await LogoutAsync());
        }

        public void Refresh()
        {
            OnPropertyChanged(nameof(WelcomeMessage));
            OnPropertyChanged(nameof(Role));
            OnPropertyChanged(nameof(IsAdmin));
            OnPropertyChanged(nameof(IsDoctor));
            OnPropertyChanged(nameof(IsPatient));
        }

        private async Task LogoutAsync()
        {
            await _auth.LogoutAsync();
            await Shell.Current.GoToAsync("//LoginPage");
        }
    }
}
