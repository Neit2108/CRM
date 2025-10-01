using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CRM.Application.Dtos.Customer;
using CRM.Application.Dtos.Employee;
using CRM.Application.Dtos.Lead;
using CRM.Application.Dtos.Opportunity;
using CRM.Application.Dtos.Project;
using CRM.Application.Interfaces.Customers;
using CRM.Application.Interfaces.Opportunity;
using CRM.Application.Interfaces.Project;
using CRM.UI.ViewModels.Base;
using System.Collections.ObjectModel;

namespace CRM.UI.ViewModels.LeadManagement
{
    public partial class ConvertStageViewModel : ViewModelBase
    {
        private readonly ICustomerService _customerService;
        private readonly IOpportunityService _opportunityService;
        private readonly IProjectService _projectService;

        [ObservableProperty]
        private bool _isDialogVisible;

        [ObservableProperty]
        private string _typeSearch;
        [ObservableProperty]
        private string _customerSearchKeyword = string.Empty;
        [ObservableProperty]
        private CustomerDto? _selectedCustomer;
        [ObservableProperty]
        private ObservableCollection<CustomerDto> _customerSuggestions;

        [ObservableProperty]
        private bool _isAddContact;

        //[ObservableProperty]
        //private string _contactName;
        //[ObservableProperty]
        //private string _contactPhone;
        //[ObservableProperty]
        //private string _contactEmail;
        //[ObservableProperty]
        //private string _contactAddress;
        //[ObservableProperty]
        //private int _contactSalutationId;
        //[ObservableProperty]
        //private string _contactRole;
        //[ObservableProperty]
        //private string _contactDescription;
        [ObservableProperty]
        private ObservableCollection<AddContactItemViewModel> _contactItems = new();

        [ObservableProperty]
        private int _employeeId;
        [ObservableProperty]
        private string _employeeSearchKeyword = string.Empty;
        [ObservableProperty]
        private int _expectedPrice;
        [ObservableProperty]
        private int _selectedProjectId;
        [ObservableProperty]
        private int _selectedProductId;
        [ObservableProperty]
        private int _productQuantity = 1;

        [ObservableProperty]
        private int _opportunityStatusId;

        [ObservableProperty]
        private bool _isValid = true;

        [ObservableProperty]
        private ObservableCollection<EmployeeDto> _employeeSuggestions;

        [ObservableProperty]
        private ObservableCollection<SalutationOption> _salutationOptions;
        [ObservableProperty]
        private ObservableCollection<OpportunityStatusOption> _opportunityStatusOptions;
        [ObservableProperty]
        private ObservableCollection<ProjectDto> _projectOptions;
        [ObservableProperty]
        private ObservableCollection<ProductDto> _productOptions;
        [ObservableProperty]
        private ProductDto? _selectedProduct;

        [ObservableProperty]
        private string? _validationMessage;

        public ConvertStageViewModel(
            ICustomerService customerService,
            IOpportunityService oppoturnityService,
            IProjectService projectService)
        {
            _customerService = customerService;
            _opportunityService = oppoturnityService;
            _projectService = projectService;

            SalutationOptions = new();
            OpportunityStatusOptions = new();
            ProjectOptions = new();
            ProductOptions = new();
            CustomerSuggestions = new();
            EmployeeSuggestions = new();
            ContactItems = new();

            //Task.Run(async () => await LoadDataAsync());

            IsValid = true;
            IsAddContact = false;
        }

        public async Task LoadDataAsync()
        {
            await LoadSalutationsAsync();
            await LoadOpportunityStatusesAsync();
            await LoadProjectsAsync();
            //await LoadProductsAsync();
        }

        #region Private Methods
        private async Task SearchCustomersAsync()
        {
            if (string.IsNullOrWhiteSpace(CustomerSearchKeyword))
            {
                SelectedCustomer = null;
                return;
            }
            var customers = new List<CustomerDto>()
            {
                new CustomerDto { Id = 1, Name = "Công ty ABC" },
                new CustomerDto { Id = 2, Name = "Công ty XYZ" },
                new CustomerDto { Id = 3, Name = "Công ty DEF" },
                new CustomerDto { Id = 4, Name = "Công ty GHI" },
                new CustomerDto { Id = 5, Name = "Công ty JKL" }
            };

            customers = customers
                .Where(c => c.Name.Contains(CustomerSearchKeyword, StringComparison.OrdinalIgnoreCase))
                .ToList();

            CustomerSuggestions.Clear();

            foreach (var cust in customers)
            {
                CustomerSuggestions.Add(cust);
            }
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

        private async Task AddAllContactAsync()
        {
            if (SelectedCustomer == null) return;
            var newContacts = new List<AddContactRequest>();
            foreach (var item in ContactItems)
            {
                var validationError = item.ValidateContactInput();
                if (validationError != null)
                {
                    ValidationMessage = validationError;
                    IsValid = false;
                    return;
                }

                var newContact = new AddContactRequest
                {
                    ContactName = item.Name,
                    ContactPhone = item.Phone,
                    ContactEmail = item.Email,
                    ContactAddress = item.Address,
                    ContactSalutationId = item.SalutationId,
                    ContactDescription = item.Description,
                    ContactRole = item.Role
                };
                newContacts.Add(newContact);

            }
            if (newContacts.Any())
            {
                await _customerService.AddContactRangeAsync(SelectedCustomer.Id, newContacts);
            }
        }

        private bool ValidateOpportunityInput()
        {
            var errors = new List<string>();
            if (SelectedCustomer == null)
            {
                errors.Add("Khách hàng phải được chọn.");
            }
            if (EmployeeId == 0)
            {
                errors.Add("Nhân viên phụ trách phải được chọn.");
            }
            if (SelectedProjectId == 0)
            {
                errors.Add("Dự án phải được chọn.");
            }
            if (SelectedProduct == null)
            {
                errors.Add("Sản phẩm phải được chọn.");
            }
            if (ProductQuantity <= 0)
            {
                errors.Add("Số lượng sản phẩm phải lớn hơn 0.");
            }
            if (ExpectedPrice <= 0)
            {
                errors.Add("Giá dự kiến phải lớn hơn 0.");
            }
            if (OpportunityStatusId == 0)
            {
                errors.Add("Trạng thái cơ hội phải được chọn.");
            }
            if (errors.Any())
            {
                ValidationMessage = string.Join("\n", errors);
                IsValid = false;
            }
            else
            {
                ValidationMessage = string.Empty;
                IsValid = true;
            }
            SaveOpportunityCommand.NotifyCanExecuteChanged();

            return IsValid;
        }

        private bool IsValidEmail(string contactEmail)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(contactEmail);
                return addr.Address == contactEmail;
            }
            catch
            {
                return false;
            }
        }

        private async Task AddOpportunityAsync()
        {
            if (SelectedCustomer == null) return;
            if (!ValidateOpportunityInput()) return;
            var newOpportunity = new AddOpportunityRequest
            {
                OpportunityName = $"Cơ hội từ {SelectedCustomer.Name}",
                OpportunityDescription = $"Cơ hội được tạo từ khách hàng {SelectedCustomer.Name}",
                OpportunityStatusId = OpportunityStatusId,
                CustomerId = SelectedCustomer.Id,
                EmployeeId = EmployeeId,
                OpportunityItems = new List<AddOpportunityItemRequest>
                {
                    new AddOpportunityItemRequest
                    {
                        ProductId = SelectedProduct?.ProductId ?? 0,
                        Quantity = ProductQuantity,
                        ExpectedPrice = ExpectedPrice,
                        Price = SelectedProduct?.ProductPrice ?? 0
                    }
                }
            };

            await _opportunityService.AddOpportunityAsync(newOpportunity);
        }

        private async Task LoadSalutationsAsync()
        {
            // Load salutations from service
            var options = await _customerService.GetAllSalutationsAsync();
            SalutationOptions = new(options);
        }

        private async Task LoadOpportunityStatusesAsync()
        {
            var options = await _opportunityService.GetAllOpportunityStatusesAsync();
            OpportunityStatusOptions = new(options);
        }

        private async Task LoadProjectsAsync()
        {
            var projects = await _projectService.GetAllProjectsAsync();
            ProjectOptions = new(projects);

        }

        private async Task LoadProductsAsync(int projectId)
        {
            var products = await _projectService.GetProductsByProjectIdAsync(projectId);
            ProductOptions = new(products);
        }

        #endregion

        #region Commands

        [RelayCommand]
        private async Task AddNewContactAsync()
        {
            ContactItems.Add(new AddContactItemViewModel());
        }

        [RelayCommand]
        private void RemoveContactItem(AddContactItemViewModel item)
        {
            if (ContactItems.Contains(item))
            {
                ContactItems.Remove(item);
            }
        }

        [RelayCommand]
        private async Task SaveContactsAsync()
        {
            try
            {
                IsValid = true;
                if (SelectedCustomer == null)
                {
                    ValidationMessage = "Vui lòng chọn khách hàng trước khi thêm liên hệ.";
                    IsValid = false;
                    return;
                }
                if (ContactItems.Count == 0)
                {
                    ValidationMessage = "Vui lòng thêm ít nhất một liên hệ.";
                    IsValid = false;
                    return;
                }

                await AddAllContactAsync();
            }
            catch (Exception)
            {
                IsValid = false;
            }
        }

        [RelayCommand]
        private async Task SaveOpportunityAsync()
        {
            try
            {
                IsValid = true;
                if (SelectedCustomer == null)
                {
                    ValidationMessage = "Vui lòng chọn khách hàng.";
                    IsValid = false;
                    return;
                }
                await AddOpportunityAsync();

                IsDialogVisible = false;
            }
            catch (Exception)
            {
                IsValid = false;
            }
        }

        [RelayCommand]
        private void Cancel()
        {
            IsDialogVisible = false;
            DialogCancelled?.Invoke();
        }

        #endregion

        #region Events
        public event Action? DialogCancelled;
        #endregion

        #region Property Changed Callbacks

        partial void OnSelectedProjectIdChanged(int value)
        {
            _ = LoadProductsAsync(value);
        }

        partial void OnEmployeeSearchKeywordChanged(string value)
        {
            _ = SearchEmployeesAsync();
        }

        partial void OnCustomerSearchKeywordChanged(string value)
        {
            _ = SearchCustomersAsync();
        }

        #endregion
    }
}
