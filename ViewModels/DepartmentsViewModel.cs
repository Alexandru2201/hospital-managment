using hospital_managment.Models;
using hospital_managment.Services;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace hospital_managment.ViewModels
{
    [QueryProperty(nameof(EditId), "editId")]
    public class DepartmentsViewModel : BaseViewModel
    {
        private readonly ApiService _api;

        public ObservableCollection<Department> Departments { get; } = new();

        // ?? Form fields ????????????????????????????????????????????????????????
        private int    _editId;
        private string _formName = string.Empty;
        private bool   _isFormVisible;

        public int    EditId         { get => _editId;   set { SetProperty(ref _editId, value); LoadForEdit(); } }
        public string FormName       { get => _formName; set => SetProperty(ref _formName, value); }
        public bool   IsFormVisible  { get => _isFormVisible; set => SetProperty(ref _isFormVisible, value); }
        public string FormTitle      => EditId == 0 ? "New Department" : "Edit Department";

        public ICommand LoadCommand        { get; }
        public ICommand ShowCreateCommand  { get; }
        public ICommand SaveCommand        { get; }
        public ICommand CancelFormCommand  { get; }
        public ICommand EditCommand        { get; }
        public ICommand DeleteCommand      { get; }

        public DepartmentsViewModel(ApiService api)
        {
            _api = api;
            Title = "Departments";

            LoadCommand       = new Command(async () => await LoadAsync());
            ShowCreateCommand = new Command(() => { EditId = 0; FormName = ""; IsFormVisible = true; OnPropertyChanged(nameof(FormTitle)); });
            SaveCommand       = new Command(async () => await SaveAsync(), () => IsNotBusy);
            CancelFormCommand = new Command(() => IsFormVisible = false);
            EditCommand       = new Command<Department>(OnEdit);
            DeleteCommand     = new Command<Department>(async d => await DeleteAsync(d), d => d is not null);
        }

        public async Task LoadAsync()
        {
            IsBusy = true;
            ErrorMessage = null;
            try
            {
                var list = await _api.GetDepartmentsAsync();
                Departments.Clear();
                foreach (var d in list) Departments.Add(d);
            }
            catch (UnauthorizedAccessException) { await HandleUnauthorizedAsync(); }
            catch (Exception ex) { ErrorMessage = ex.Message; }
            finally { IsBusy = false; }
        }

        private void OnEdit(Department dept)
        {
            EditId   = dept.Id;
            FormName = dept.Name;
            IsFormVisible = true;
            OnPropertyChanged(nameof(FormTitle));
        }

        private async void LoadForEdit()
        {
            if (EditId == 0) return;
            try
            {
                var dept = await _api.GetDepartmentAsync(EditId);
                FormName = dept.Name;
            }
            catch { /* ignore; caller already set FormName */ }
        }

        private async Task SaveAsync()
        {
            if (string.IsNullOrWhiteSpace(FormName) || FormName.Length < 3 || FormName.Length > 50)
            {
                ErrorMessage = "Name must be 3–50 characters.";
                return;
            }

            IsBusy = true;
            ErrorMessage = null;
            try
            {
                var dept = new Department { Id = EditId, Name = FormName.Trim() };
                if (EditId == 0)
                    await _api.CreateDepartmentAsync(dept);
                else
                    await _api.UpdateDepartmentAsync(dept);

                IsFormVisible = false;
                await LoadAsync();
            }
            catch (UnauthorizedAccessException) { await HandleUnauthorizedAsync(); }
            catch (Exception ex) { ErrorMessage = ex.Message; }
            finally { IsBusy = false; }
        }

        private async Task DeleteAsync(Department dept)
        {
            bool confirm = await Shell.Current.DisplayAlert(
                "Delete", $"Delete '{dept.Name}'?", "Yes", "No");
            if (!confirm) return;

            IsBusy = true;
            try
            {
                await _api.DeleteDepartmentAsync(dept.Id);
                await LoadAsync();
            }
            catch (UnauthorizedAccessException) { await HandleUnauthorizedAsync(); }
            catch (Exception ex) { ErrorMessage = ex.Message; }
            finally { IsBusy = false; }
        }
    }
}
