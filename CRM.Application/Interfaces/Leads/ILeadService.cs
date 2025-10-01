using CRM.Application.Dtos.Lead;
using CRM.Shared.Results;

namespace CRM.Application.Interfaces.Leads
{
    public interface ILeadService
    {
        Task<Result<LeadDto>> UpdateLeadAsync(UpdateLeadStageRequest request);
        Task<Result<LeadDto>> AddLeadAsync(AddLeadRequest request);
        Task<PagedResult<LeadDto>> GetAllLeadsAsync(GetLeadRequest request);
        Task<IEnumerable<LeadPotentialLevelDto>> GetAllLeadPotentialLevelsAsync();
        Task<IEnumerable<LeadStageDto>> GetAllLeadStagesAsync();
        Task<IEnumerable<LeadSourceDto>> GetAllLeadSourcesAsync();
    }
}
