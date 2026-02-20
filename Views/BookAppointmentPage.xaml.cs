using hospital_managment.ViewModels;

namespace hospital_managment.Views
{
    public partial class BookAppointmentPage : ContentPage
    {
        private readonly BookAppointmentViewModel _vm;

        public BookAppointmentPage(BookAppointmentViewModel vm)
        {
            InitializeComponent();
            BindingContext = _vm = vm;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            // Only load pickers on a fresh create (id == 0); edit path loads in QueryProperty setter
            if (_vm.AppointmentId == 0)
                await _vm.LoadPickersAsync();
        }
    }
}
