using hospital_managment.ViewModels;

namespace hospital_managment.Views
{
    public partial class DepartmentsPage : ContentPage
    {
        private readonly DepartmentsViewModel _vm;

        public DepartmentsPage(DepartmentsViewModel vm)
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
