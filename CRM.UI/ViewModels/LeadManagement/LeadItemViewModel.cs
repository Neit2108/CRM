using CommunityToolkit.Mvvm.ComponentModel;
using CRM.Application.Dtos.Lead;
using CRM.Application.Interfaces.Leads;
using CRM.UI.ViewModels.Base;

namespace CRM.UI.ViewModels.LeadManagement
{
    public partial class LeadItemViewModel : ViewModelBase
    {
        private readonly ILeadService _leadService;

        [ObservableProperty]
        private bool _isSelected;
        [ObservableProperty]
        private string _currentStatusDisplay;
        [ObservableProperty]
        private LeadDto _leadDto;
        [ObservableProperty]
        private StatusOption _currentStatusOption;

        public LeadItemViewModel(LeadDto leadDto, int index, ILeadService leadService)
        {
            _leadService = leadService;
            LeadDto = leadDto;
            CurrentStatusDisplay = leadDto.Status.ToString();
            Index = index;
        }

        public int Index { get; set; }

        public int Id => LeadDto.Id;
        public string? Code => LeadDto.Code;
        public string Name => LeadDto.Name;
        public string? Company => LeadDto.Company;
        public string? Phone => LeadDto.Phone;
        public string? Email => LeadDto.Email;
        public string? Address => LeadDto.Address;
        public string PotentialLevel => LeadDto.PotentialLevel;
        public string Status => LeadDto.Status;
        public int StatusId => LeadDto.StatusId;
        public string EmployeeName => LeadDto.EmployeeName;

        public async Task UpdateStatus(int newStatus)
        {
            var updateLeadRequest = new UpdateLeadStageRequest
            {
                Id = LeadDto.Id,
                StatusId = newStatus
            };
            var result = await _leadService.UpdateLeadAsync(updateLeadRequest);
            if (result.IsSuccess)
            {
                LeadDto = result.Value;
                CurrentStatusDisplay = LeadDto.Status;
                OnPropertyChanged(nameof(Status));
            }
        }

        public void RefreshProperties()
        {
            OnPropertyChanged(nameof(Id));
            OnPropertyChanged(nameof(Code));
            OnPropertyChanged(nameof(Name));
            OnPropertyChanged(nameof(Company));
            OnPropertyChanged(nameof(Phone));
            OnPropertyChanged(nameof(Email));
            OnPropertyChanged(nameof(Address));
            OnPropertyChanged(nameof(PotentialLevel));
            OnPropertyChanged(nameof(Status));
            OnPropertyChanged(nameof(EmployeeName));
        }

    }

    public class StatusOption
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}
