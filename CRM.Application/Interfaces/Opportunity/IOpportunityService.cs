using CRM.Application.Dtos.Lead;
using CRM.Application.Dtos.Opportunity;

namespace CRM.Application.Interfaces.Opportunity
{
    public interface IOpportunityService
    {
        Task<List<OpportunityStatusOption>> GetAllOpportunityStatusesAsync();
        Task<OpportunityDto> AddOpportunityAsync(AddOpportunityRequest request);
    }
}
