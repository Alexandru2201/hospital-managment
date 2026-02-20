using hospital_managment.Models;
using hospital_managment.Services;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace hospital_managment.ViewModels
{
    public class DoctorsViewModel : BaseViewModel
    {
        private readonly ApiService _api;

        public ObservableCollection<Doctor>     Doctors     { get; } = new();
        public ObservableCollection<Department> Departments { get; } = new();

        // ?? Form ??????????????????????????????????????????????????????????????
        private int        _editId;
        private string     _formFullName = string.Empty;
        private string     _formEmail    = string.Empty;
        private Department? _formDept;
        private bool       _isFormVisible;

        public int        EditId        { get => _editId;        set => SetProperty(ref _editId, value); }
        public string     FormFullName  { get => _formFullName;  set => SetProperty(ref _formFullName, value); }
        public string     FormEmail     { get => _formEmail;     set => SetProperty(ref _formEmail, value); }
        public Department? FormDept     { get => _formDept;      set => SetProperty(ref _formDept, value); }
        public bool       IsFormVisible { get => _isFormVisible; set => SetProperty(ref _isFormVisible, value); }
        public string     FormTitle     => EditId == 0 ? "New Doctor" : "Edit Doctor";

        public ICommand LoadCommand       { get; }
        public ICommand ShowCreateCommand { get; }
        public ICommand SaveCommand       { get; }
        public ICommand CancelFormCommand { get; }
        public ICommand EditCommand       { get; }
        public ICommand DeleteCommand     { get; }

        public DoctorsViewModel(ApiService api)
        {
            _api = api;
            Title = "Doctors";

            LoadCommand       = new Command(async () => await LoadAsync());
            ShowCreateCommand = new Command(async () => await ShowCreateAsync());
            SaveCommand       = new Command(async () => await SaveAsync(), () => IsNotBusy);
            CancelFormCommand = new Command(() => IsFormVisible = false);
            EditCommand       = new Command<Doctor>(async d => await ShowEditAsync(d));
            DeleteCommand     = new Command<Doctor>(async d => await DeleteAsync(d));
        }

        public async Task LoadAsync()
        {
            IsBusy = true;
            ErrorMessage = null;
            try
            {
                var depts   = await _api.GetDepartmentsAsync();
                var doctors = await _api.GetDoctorsAsync();

                Departments.Clear();
                foreach (var d in depts) Departments.Add(d);

                Doctors.Clear();
                foreach (var d in doctors) Doctors.Add(d);
            }
            catch (UnauthorizedAccessException) { await HandleUnauthorizedAsync(); }
            catch (Exception ex) { ErrorMessage = ex.Message; }
            finally { IsBusy = false; }
        }

        private async Task ShowCreateAsync()
        {
            if (Departments.Count == 0)
                await LoadAsync();

            EditId       = 0;
            FormFullName = "";
            FormEmail    = "";
            FormDept     = Departments.FirstOrDefault();
            IsFormVisible = true;
            OnPropertyChanged(nameof(FormTitle));
        }

        private async Task ShowEditAsync(Doctor doc)
        {
            if (Departments.Count == 0)
                await LoadAsync();

            EditId       = doc.Id;
            FormFullName = doc.FullName;
            FormEmail    = doc.Email;
            FormDept     = Departments.FirstOrDefault(d => d.Id == doc.DepartmentId);
            IsFormVisible = true;
            OnPropertyChanged(nameof(FormTitle));
        }

        private async Task SaveAsync()
        {
            ErrorMessage = null;
            if (string.IsNullOrWhiteSpace(FormFullName)) { ErrorMessage = "Full name is required."; return; }
            if (string.IsNullOrWhiteSpace(FormEmail))    { ErrorMessage = "Email is required.";     return; }
            if (FormDept is null)                        { ErrorMessage = "Department is required."; return; }

            IsBusy = true;
            try
            {
                var doc = new Doctor
                {
                    Id           = EditId,
                    FullName     = FormFullName.Trim(),
                    Email        = FormEmail.Trim(),
                    DepartmentId = FormDept.Id
                };

                if (EditId == 0) await _api.CreateDoctorAsync(doc);
                else             await _api.UpdateDoctorAsync(doc);

                IsFormVisible = false;
                await LoadAsync();
            }
            catch (UnauthorizedAccessException) { await HandleUnauthorizedAsync(); }
            catch (Exception ex) { ErrorMessage = ex.Message; }
            finally { IsBusy = false; }
        }

        private async Task DeleteAsync(Doctor doc)
        {
            bool confirm = await Shell.Current.DisplayAlert(
                "Delete", $"Delete '{doc.FullName}'?", "Yes", "No");
            if (!confirm) return;

            IsBusy = true;
            try
            {
                await _api.DeleteDoctorAsync(doc.Id);
                await LoadAsync();
            }
            catch (UnauthorizedAccessException) { await HandleUnauthorizedAsync(); }
            catch (Exception ex) { ErrorMessage = ex.Message; }
            finally { IsBusy = false; }
        }
    }
}
