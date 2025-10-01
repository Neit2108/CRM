using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace CRM.UI.ViewModels.Base
{
    public abstract partial class ViewModelBase : ObservableObject, IDisposable
    {
        private bool _isBusy;
        private string _title = string.Empty;
        private bool _isInitialized;
        private bool _hasErrors;
        private string _errorMessage = string.Empty;

        [ObservableProperty]
        private bool isLoading;

        public bool IsBusy
        {
            get => _isBusy;
            set
            {
                if (SetProperty(ref _isBusy, value))
                {
                    OnPropertyChanged(nameof(IsNotBusy));
                }
            }
        }

        public bool IsNotBusy => !IsBusy;

        public string Title
        {
            get => _title;
            set => SetProperty(ref _title, value);
        }

        public bool IsInitialized
        {
            get => _isInitialized;
            set => SetProperty(ref _isInitialized, value);
        }

        public bool HasErrors
        {
            get => _hasErrors;
            set => SetProperty(ref _hasErrors, value);
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set
            {
                if (SetProperty(ref _errorMessage, value))
                {
                    HasErrors = !string.IsNullOrEmpty(value);
                }
            }
        }

        public virtual Task InitializeAsync(object parameter = null)
        {
            return Task.CompletedTask;
        }

        public virtual Task RefreshAsync()
        {
            return Task.CompletedTask;
        }

        protected virtual void OnNavigatedTo(object parameter)
        {
        }

        protected virtual void OnNavigatedFrom()
        {
        }

        public virtual void Dispose()
        {
            // Override in derived classes to clean up resources
        }

        protected void ClearErrors()
        {
            ErrorMessage = string.Empty;
            HasErrors = false;
        }

        protected void SetError(string message)
        {
            ErrorMessage = message;
            HasErrors = true;
        }

        [RelayCommand]
        protected virtual async Task RefreshCommand()
        {
            await RefreshAsync();
        }
    }
}
