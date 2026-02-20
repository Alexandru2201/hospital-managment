using hospital_managment.ViewModels;

namespace hospital_managment.Views
{
    public partial class ReviewsPage : ContentPage
    {
        private readonly ReviewsViewModel _vm;

        public ReviewsPage(ReviewsViewModel vm)
        {
            InitializeComponent();
            BindingContext = _vm = vm;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await _vm.LoadAsync();
        }
    }
}
