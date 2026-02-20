using hospital_managment.Models;
using hospital_managment.Services;
using System.Windows.Input;

namespace hospital_managment.ViewModels
{
    /// <summary>
    /// Handles Create and Edit for a Review.
    /// Navigated to with ?appointmentId=X  (create)  or  ?reviewId=X  (edit).
    /// </summary>
    [QueryProperty(nameof(AppointmentId), "appointmentId")]
    [QueryProperty(nameof(ReviewId),      "reviewId")]
    public class ReviewFormViewModel : BaseViewModel
    {
        private readonly ApiService  _api;
        private readonly AuthService _auth;

        private int    _reviewId;
        private int    _appointmentId;
        private int    _rating = 1;
        private string _comment = string.Empty;

        public int    ReviewId      { get => _reviewId;      set { SetProperty(ref _reviewId, value);      if (value != 0) _ = LoadAsync(); } }
        public int    AppointmentId { get => _appointmentId; set => SetProperty(ref _appointmentId, value); }
        public int    Rating        { get => _rating;        set => SetProperty(ref _rating, value); }
        public string Comment       { get => _comment;       set => SetProperty(ref _comment, value); }

        public string FormTitle => ReviewId == 0 ? "Write Review" : "Edit Review";

        public ICommand SaveCommand   { get; }
        public ICommand CancelCommand { get; }

        public ReviewFormViewModel(ApiService api, AuthService auth)
        {
            _api  = api;
            _auth = auth;
            Title = "Review";

            SaveCommand   = new Command(async () => await SaveAsync(), () => IsNotBusy);
            CancelCommand = new Command(async () => await Shell.Current.GoToAsync(".."));
        }

        private async Task LoadAsync()
        {
            IsBusy = true;
            try
            {
                var r = await _api.GetReviewAsync(ReviewId);
                AppointmentId = r.AppointmentId;
                Rating        = r.Rating;
                Comment       = r.Comment ?? string.Empty;
                OnPropertyChanged(nameof(FormTitle));
            }
            catch (Exception ex) { ErrorMessage = ex.Message; }
            finally { IsBusy = false; }
        }

        private async Task SaveAsync()
        {
            ErrorMessage = null;
            if (Rating < 1 || Rating > 5) { ErrorMessage = "Rating must be between 1 and 5."; return; }
            if (Comment.Length > 500)     { ErrorMessage = "Comment cannot exceed 500 characters."; return; }

            IsBusy = true;
            try
            {
                var review = new Review
                {
                    Id            = ReviewId,
                    AppointmentId = AppointmentId,
                    Rating        = Rating,
                    Comment       = string.IsNullOrWhiteSpace(Comment) ? null : Comment.Trim()
                };

                if (ReviewId == 0) await _api.CreateReviewAsync(review);
                else               await _api.UpdateReviewAsync(review);

                await Shell.Current.GoToAsync("..");
            }
            catch (UnauthorizedAccessException) { await HandleUnauthorizedAsync(); }
            catch (Exception ex) { ErrorMessage = ex.Message; }
            finally { IsBusy = false; }
        }
    }
}
