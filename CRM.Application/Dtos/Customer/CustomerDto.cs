namespace CRM.Application.Dtos.Customer
{
    public class CustomerDto
    {
        public int Id { get; set; }
        public string? Code { get; set; }
        public string Name { get; set; } = null!;
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
        public string? Description { get; set; }
        //public string Status { get; set; } = null!;
        //public string EmployeeName { get; set; } = null!;
    }
}
