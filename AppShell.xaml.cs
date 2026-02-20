using hospital_managment.Views;

namespace hospital_managment
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            // Register all modal / detail routes
            Routing.RegisterRoute("DepartmentsPage",       typeof(DepartmentsPage));
            Routing.RegisterRoute("DoctorsPage",           typeof(DoctorsPage));
            Routing.RegisterRoute("AppointmentsPage",      typeof(AppointmentsPage));
            Routing.RegisterRoute("BookAppointmentPage",   typeof(BookAppointmentPage));
            Routing.RegisterRoute("AdminAppointmentFormPage", typeof(BookAppointmentPage));
            Routing.RegisterRoute("ReviewsPage",           typeof(ReviewsPage));
            Routing.RegisterRoute("ReviewFormPage",        typeof(ReviewFormPage));
        }
    }
}
