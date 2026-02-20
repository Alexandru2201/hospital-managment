using hospital_managment.ViewModels;

namespace hospital_managment.Views
{
    public partial class ReviewFormPage : ContentPage
    {
        public ReviewFormPage(ReviewFormViewModel vm)
        {
            InitializeComponent();
            BindingContext = vm;
        }
    }
}
