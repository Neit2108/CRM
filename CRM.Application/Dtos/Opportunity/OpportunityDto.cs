namespace CRM.Application.Dtos.Opportunity
{
    public class OpportunityDto
    {
        public int OpportunityId { get; set; }

        public string? OpportunityCode { get; set; }

        public string OpportunityName { get; set; } = null!;

        public string? OpportunityDescription { get; set; }

        public DateOnly EndDate { get; set; }

        public DateTime? CreateDate { get; set; }

        public int CustomerId { get; set; }

        public int OpportunityStageId { get; set; }

        public int EmployeeId { get; set; }

    }
}
