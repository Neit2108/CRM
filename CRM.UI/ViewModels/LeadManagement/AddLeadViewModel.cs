using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CRM.Application.Dtos.Employee;
using CRM.Application.Dtos.Lead;
using CRM.Application.Interfaces.Leads;
using CRM.UI.ViewModels.Base;
using System.Collections.ObjectModel;

namespace CRM.UI.ViewModels.LeadManagement
{
    public partial class AddLeadViewModel : ViewModelBase
    {
        private readonly ILeadService _leadService;

        //[ObservableProperty]
        //private string? code;

        [ObservableProperty]
        private string name = string.Empty;

        [ObservableProperty]
        private string? company;

        [ObservableProperty]
        private string? phone;

        [ObservableProperty]
        private string? email;

        [ObservableProperty]
        private string employeeName = string.Empty;

        [ObservableProperty]
        private int employeeId;

        [ObservableProperty]
        public string employeeSearchKeyword = string.Empty;

        public ObservableCollection<EmployeeDto> EmployeeSuggestions { get; } = new();

        [ObservableProperty]
        private string? address;

        [ObservableProperty]
        private int sourceId;

        //[ObservableProperty]
        //private string potentialLevel = string.Empty;

        [ObservableProperty]
        private int potentialLevelId;

        //[ObservableProperty]
        //private string status = string.Empty;

        [ObservableProperty]
        private int statusId;

        [ObservableProperty]
        private string? validationMessage;

        [ObservableProperty]
        private bool isValid;

        public List<LeadPotentialLevelDto> PotentialLevelOptions { get; private set; }

        public List<LeadStageDto> StatusOptions { get; private set; }

        public List<LeadSourceDto> SourceOptions { get; private set; }

        public AddLeadViewModel(ILeadService leadService)
        {
            _leadService = leadService;
            // Set default values
            Task.Run(async () =>
            {
                await LoadDataAsync();
            });
            IsValid = true;
        }


        private async Task LoadDataAsync()
        {
            await GetPotentialLevelAsync();
            await GetLeadStageAsync();
            await GetLeadSourceAsync();
        }

        #region Command
        [RelayCommand]
        private async Task SaveAsync()
        {
            if (!ValidateInput())
                return;

            var newLeadResult = await _leadService.AddLeadAsync(new AddLeadRequest
            {
                Name = Name,
                Company = Company,
                Phone = Phone,
                Email = Email,
                Address = Address,
                SourceId = SourceId,
                PotentialLevelId = PotentialLevelId,
                StatusId = StatusId,
                EmployeeId = EmployeeId
            });

            if (!newLeadResult.IsSuccess)
            {
                ValidationMessage = newLeadResult.Error.Message;
                return;
            }

            LeadCreated?.Invoke(newLeadResult.Value);
        }

        private bool CanSave() => IsValid;

        [RelayCommand]
        private void Cancel()
        {
            DialogCancelled?.Invoke();
        }

        #endregion

        #region Validation

        private bool ValidateInput()
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(Name))
                errors.Add("Tên khách hàng là bắt buộc");

            //if (string.IsNullOrWhiteSpace(EmployeeName))
            //    errors.Add("Nhân sự phụ trách là bắt buộc");
            if (EmployeeId == 0)
                errors.Add("Nhân sự phụ trách không hợp lệ");

            if (!string.IsNullOrWhiteSpace(Email) && !IsValidEmail(Email))
                errors.Add("Định dạng email không hợp lệ");

            if (!string.IsNullOrWhiteSpace(Phone) && !IsValidPhone(Phone))
                errors.Add("Định dạng số điện thoại không hợp lệ");

            if (errors.Any())
            {
                ValidationMessage = string.Join("; ", errors);
                IsValid = false;
            }
            else
            {
                ValidationMessage = null;
                IsValid = true;
            }

            // Thông báo cho SaveCommand cập nhật CanExecute
            SaveCommand.NotifyCanExecuteChanged();

            return IsValid;
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        private bool IsValidPhone(string phone)
        {
            var cleanPhone = phone.Replace(" ", "").Replace("-", "").Replace("(", "").Replace(")", "");
            return cleanPhone.Length >= 10 && cleanPhone.All(char.IsDigit);
        }

        #endregion

        #region Private Methods

        private async Task GetPotentialLevelAsync()
        {
            var leadPotentialLevels = await _leadService.GetAllLeadPotentialLevelsAsync();

            PotentialLevelOptions = new(leadPotentialLevels);
        }

        private async Task GetLeadStageAsync()
        {
            var leadStages = await _leadService.GetAllLeadStagesAsync();

            StatusOptions = new(leadStages);
        }

        private async Task GetLeadSourceAsync()
        {
            var leadSources = await _leadService.GetAllLeadSourcesAsync();

            SourceOptions = new(leadSources);
        }

        private async Task SearchEmployeesAsync()
        {
            if (string.IsNullOrWhiteSpace(EmployeeSearchKeyword))
            {
                EmployeeSuggestions.Clear();
                return;
            }
            var employees = new List<EmployeeDto>()
            {
                new EmployeeDto { Id = 1, Name = "Nguyen Van A" },
                new EmployeeDto { Id = 2, Name = "Tran Thi B" },
                new EmployeeDto { Id = 3, Name = "Le Van C" },
                new EmployeeDto { Id = 4, Name = "Pham Thi D" },
                new EmployeeDto { Id = 5, Name = "Hoang Van E" }
            };

            employees = employees
                .Where(e => e.Name.Contains(EmployeeSearchKeyword, StringComparison.OrdinalIgnoreCase))
                .ToList();

            EmployeeSuggestions.Clear();
            foreach (var emp in employees)
            {
                EmployeeSuggestions.Add(emp);
            }
        }

        #endregion

        #region Public Methods

        public void LoadLead(LeadDto lead)
        {
            //Code = lead.Code;
            Name = lead.Name;
            Company = lead.Company;
            Phone = lead.Phone;
            Email = lead.Email;
            EmployeeName = lead.EmployeeName;
            Address = lead.Address;
            //PotentialLevel = lead.PotentialLevel;
            //Status = lead.Status;

            //ValidateInput();
        }

        #endregion

        #region Events

        public event Action<LeadDto>? LeadCreated;
        public event Action? DialogCancelled;

        #endregion

        #region Property Changed Callbacks

        partial void OnEmployeeSearchKeywordChanged(string value)
        {
            _ = SearchEmployeesAsync();
        }

        partial void OnNameChanged(string value) => ValidateInput();

        partial void OnEmployeeNameChanged(string value)
        {
            var selectedEmployee = EmployeeSuggestions.FirstOrDefault(e => e.Name.Equals(value, StringComparison.OrdinalIgnoreCase));
            if (selectedEmployee != null)
            {
                EmployeeId = selectedEmployee.Id;
            }
            else
            {
                EmployeeId = 0; // Hoặc một giá trị mặc định khác nếu không tìm thấy
            }
            ValidateInput();
        }

        #endregion
    }
}
