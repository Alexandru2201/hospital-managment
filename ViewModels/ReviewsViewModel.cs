using hospital_managment.Models;
using hospital_managment.Services;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace hospital_managment.ViewModels
{
    public class ReviewsViewModel : BaseViewModel
    {
        private readonly ApiService  _api;
        private readonly AuthService _auth;

        public ObservableCollection<Review> Reviews { get; } = new();

        public bool IsAdmin => _auth.CurrentRole == "Admin";

        public ICommand LoadCommand   { get; }
        public ICommand EditCommand   { get; }
        public ICommand DeleteCommand { get; }

        public ReviewsViewModel(ApiService api, AuthService auth)
        {
            _api  = api;
            _auth = auth;
            Title = "Reviews";

            LoadCommand   = new Command(async () => await LoadAsync());
            EditCommand   = new Command<Review>(async r =>
                await Shell.Current.GoToAsync($"ReviewFormPage?reviewId={r.Id}"));
            DeleteCommand = new Command<Review>(async r => await DeleteAsync(r));
        }

        public async Task LoadAsync()
        {
            IsBusy = true;
            ErrorMessage = null;
            try
            {
                var list = await _api.GetReviewsAsync();
                Reviews.Clear();
                foreach (var r in list) Reviews.Add(r);
            }
            catch (UnauthorizedAccessException) { await HandleUnauthorizedAsync(); }
            catch (Exception ex) { ErrorMessage = ex.Message; }
            finally { IsBusy = false; }
        }

        private async Task DeleteAsync(Review review)
        {
            bool confirm = await Shell.Current.DisplayAlert(
                "Delete", "Delete this review?", "Yes", "No");
            if (!confirm) return;

            IsBusy = true;
            try
            {
                await _api.DeleteReviewAsync(review.Id);
                await LoadAsync();
            }
            catch (UnauthorizedAccessException) { await HandleUnauthorizedAsync(); }
            catch (Exception ex) { ErrorMessage = ex.Message; }
            finally { IsBusy = false; }
        }
    }
}
