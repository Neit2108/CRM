using CommunityToolkit.Mvvm.ComponentModel;
using CRM.Application.Dtos.Customer;
using CRM.UI.ViewModels.Base;

namespace CRM.UI.ViewModels.CustomerManagement
{
    public partial class CustomerItemViewModel : ViewModelBase
    {
        [ObservableProperty]
        private bool _isSelected;
        [ObservableProperty]
        private CustomerDto _customerDto;

        public CustomerItemViewModel(CustomerDto customerDto, int index)
        {
            CustomerDto = customerDto;
            Index = index;
        }

        public int Index { get; set; }

        public int Id => CustomerDto.Id;
        public string? Code => CustomerDto.Code;
        public string Name => CustomerDto.Name;
        public string? Phone => CustomerDto.Phone;
        public string? Email => CustomerDto.Email;
        public string? Address => CustomerDto.Address;
        public string? Description => CustomerDto.Description;
    }
}
