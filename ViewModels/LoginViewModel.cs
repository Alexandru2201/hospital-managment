using hospital_managment.Services;
using System.Windows.Input;

namespace hospital_managment.ViewModels
{
    public class LoginViewModel : BaseViewModel
    {
        private readonly AuthService _auth;
        private string _email = string.Empty;
        private string _password = string.Empty;

        public string Email    { get => _email;    set => SetProperty(ref _email, value); }
        public string Password { get => _password; set => SetProperty(ref _password, value); }

        public ICommand LoginCommand { get; }

        public LoginViewModel(AuthService auth)
        {
            _auth = auth;
            Title = "Login";
            LoginCommand = new Command(async () => await LoginAsync(), () => IsNotBusy);

            // Test routine
            Email = "admin@hospital.com";
            Password = "admin123";
        }

        private async Task LoginAsync()
        {
            ErrorMessage = null;

            if (string.IsNullOrWhiteSpace(Email))    { ErrorMessage = "Email is required.";    return; }
            if (string.IsNullOrWhiteSpace(Password)) { ErrorMessage = "Password is required."; return; }

            IsBusy = true;
            try
            {
                var (success, error) = await _auth.LoginAsync(Email, Password);
                if (!success)
                {
                    ErrorMessage = error ?? "Login failed.";
                    return;
                }
                await Shell.Current.GoToAsync("//HomePage");
            }
            finally { IsBusy = false; }
        }
    }
}
