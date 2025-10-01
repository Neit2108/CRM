using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CRM.Application.Dtos.Customer;
using CRM.Application.Interfaces.Customers;
using CRM.UI.ViewModels.Base;
using System.Collections.ObjectModel;

namespace CRM.UI.ViewModels.CustomerManagement
{
    public partial class CustomerManagementViewModel : ViewModelBase
    {
        private readonly ICustomerService _customerService;

        [ObservableProperty]
        private ObservableCollection<CustomerItemViewModel> _customerItems = new();
        [ObservableProperty]
        private string searchText = string.Empty;
        [ObservableProperty]
        private int currentPage;
        [ObservableProperty]
        private int recordsPerPage;
        [ObservableProperty]
        private int totalRecords;
        [ObservableProperty]
        private string totalRecordsText = string.Empty;
        [ObservableProperty]
        private bool isLoading;

        public CustomerManagementViewModel(
            ICustomerService customerService)
        {
            _customerService = customerService;

            CurrentPage = 1;
            RecordsPerPage = 10;
            TotalRecords = 0;
        }

        public static readonly List<int> RecordsPerPageOptions = new() { 10, 25, 50, 100 };

        public int TotalPages => (int)Math.Ceiling((double)TotalRecords / RecordsPerPage);

        #region Commands
        [RelayCommand]
        private async Task SearchAsync()
        {
            CurrentPage = 1;
            await InitializeAsync();
        }

        [RelayCommand]
        private void CreateNew()
        {
            CreateNewRequested?.Invoke();
        }

        [RelayCommand]
        private async Task ChangeRecordsPerPage(int newRecordsPerPage)
        {
            RecordsPerPage = newRecordsPerPage;
            CurrentPage = 1;
            await InitializeAsync();
        }

        // Pagination
        [RelayCommand(CanExecute = nameof(CanExecuteFirstPage))]
        private async Task FirstPage()
        {
            CurrentPage = 1;
            await InitializeAsync();
        }
        private bool CanExecuteFirstPage() => CurrentPage > 1;

        [RelayCommand(CanExecute = nameof(CanExecutePreviousPage))]
        private async Task PreviousPage()
        {
            if (CurrentPage > 1)
            {
                CurrentPage--;
                await InitializeAsync();
            }
        }
        private bool CanExecutePreviousPage() => CurrentPage > 1;

        [RelayCommand(CanExecute = nameof(CanExecuteNextPage))]
        private async Task NextPage()
        {
            if (CurrentPage < TotalPages)
            {
                CurrentPage++;
                await InitializeAsync();
            }
        }
        private bool CanExecuteNextPage() => CurrentPage < TotalPages;

        [RelayCommand(CanExecute = nameof(CanExecuteLastPage))]
        private async Task LastPage()
        {
            CurrentPage = TotalPages;
            await InitializeAsync();
        }
        private bool CanExecuteLastPage() => CurrentPage < TotalPages;

        [RelayCommand]
        private async Task GoToPage(int pageNumber)
        {
            if (pageNumber >= 1 && pageNumber <= TotalPages)
            {
                CurrentPage = pageNumber;
                await InitializeAsync();
            }
            else
            {
                CurrentPage = 1;
                await InitializeAsync();
            }
        }

        #endregion

        #region Public Methods

        public async Task InitializeAsync()
        {
            IsLoading = true;
            try
            {
                var getCustomersRequest = new GetCustomerRequest
                {
                    Keyword = SearchText,
                    PageNumber = CurrentPage,
                    PageSize = RecordsPerPage
                };

                var leadDatas = await _customerService.GetAllCustomersAsync(getCustomersRequest);

                CustomerItems.Clear();
                int index = (CurrentPage - 1) * RecordsPerPage + 1;

                foreach (var lead in leadDatas.Items)
                {
                    CustomerItems.Add(new CustomerItemViewModel(lead, index++));
                }

                TotalRecords = leadDatas.TotalCount;
                TotalRecordsText = $"Tổng số: {TotalRecords} bản ghi";
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Lỗi tải dữ liệu: {ex.Message}");
            }
            finally
            {
                IsLoading = false;
            }
        }

        #endregion

        #region Events

        public event Action? CreateNewRequested;
        public event Action<List<CustomerDto>>? CustomersRemoved;

        #endregion
    }
}
