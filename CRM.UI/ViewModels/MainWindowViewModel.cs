using CommunityToolkit.Mvvm.ComponentModel;
using CRM.Application.Dtos.User;
using CRM.UI.Services.Session;
using CRM.UI.ViewModels.Base;
using CRM.UI.Views.Dashboard;

namespace CRM.UI.ViewModels
{
    public partial class MainWindowViewModel : ViewModelBase
    {
        private readonly ISessionService _sessionService;
        private object _currentView;

        [ObservableProperty]
        private AccountDto? _currentAccount;

        public object CurrentView
        {
            get => _currentView;
            set
            {
                _currentView = value;
                OnPropertyChanged(nameof(CurrentView));
            }
        }

        public MainWindowViewModel(ISessionService sessionService)
        {
            CurrentView = new DashboardView();
            _sessionService = sessionService;

            _ = LoadUserAsync();
        }

        private async Task LoadUserAsync()
        {
            try
            {
                IsBusy = true;
                CurrentAccount = _sessionService.CurrentAccount;
                ClearErrors();
            }
            catch (Exception ex)
            {
                SetError($"Lỗi khi lấy account hiện tại : {ex.Message}");
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}
