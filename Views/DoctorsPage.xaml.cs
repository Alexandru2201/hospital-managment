using hospital_managment.ViewModels;

namespace hospital_managment.Views
{
    public partial class DoctorsPage : ContentPage
    {
        private readonly DoctorsViewModel _vm;

        public DoctorsPage(DoctorsViewModel vm)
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
