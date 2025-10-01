using CRM.Application.Dtos.Lead;
using CRM.Application.Dtos.Opportunity;
using CRM.Application.Interfaces.Opportunity;
using CRM.Domain.Interfaces;
using CRM.Domain.Models;

namespace CRM.Application.Services
{
    public class OpportunityService(
        IRepository<OpportunityStage> opportunityStageRepository,
        IRepository<Opportunity> opportunityRepository,
        IUnitOfWork unitOfWork) : IOpportunityService
    {
        public async Task<OpportunityDto> AddOpportunityAsync(AddOpportunityRequest request)
        {
            var opportunity = new Opportunity
            {
                OpportunityName = request.OpportunityName,
                OpportunityDescription = request.OpportunityDescription,
                OpportunityStageId = request.OpportunityStatusId,
                CustomerId = request.CustomerId,
                EmployeeId = request.EmployeeId,
                CreateDate = DateTime.UtcNow,
                CreateBy = request.EmployeeId.ToString()
            };

            var opportunityItems = request.OpportunityItems.Select(item => new OpportunityItem
            {
                ProductId = item.ProductId,
                Quantity = item.Quantity,
                SalePrice = item.Price,
                ExceptedProfit = item.ExpectedPrice
            }).ToList();

            opportunity.OpportunityItems = opportunityItems;

            await opportunityRepository.AddAsync(opportunity);
            await unitOfWork.SaveChangesAsync();

            return new OpportunityDto
            {
                OpportunityId = opportunity.OpportunityId,
                OpportunityCode = opportunity.OpportunityCode,
                OpportunityName = opportunity.OpportunityName,
                OpportunityDescription = opportunity.OpportunityDescription,
                EndDate = opportunity.EndDate,
                CreateDate = opportunity.CreateDate,
                CustomerId = opportunity.CustomerId,
                OpportunityStageId = opportunity.OpportunityStageId,
                EmployeeId = opportunity.EmployeeId
            };
        }

        public async Task<List<OpportunityStatusOption>> GetAllOpportunityStatusesAsync()
        {
            var stages = await opportunityStageRepository.GetAllAsync();
            return stages
                .Select(s => new OpportunityStatusOption
                {
                    Id = s.OpportunityStageId,
                    Name = s.OpportunityStageName
                })
                .ToList();
        }
    }
}
