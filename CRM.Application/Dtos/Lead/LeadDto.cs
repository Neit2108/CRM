namespace CRM.Application.Dtos.Lead
{
    public sealed class LeadDto
    {
        // Id
        public int Id { get; set; }

        //Code
        public string? Code { get; set; }

        //Tên
        public string Name { get; set; } = null!;

        //Công ty
        public string? Company { get; set; }

        //Điện thoại
        public string? Phone { get; set; }

        //Email
        public string? Email { get; set; }

        // Địa chỉ
        public string? Address { get; set; }

        // Mức độ tiềm năng
        public string PotentialLevel { get; set; } = string.Empty;
        public int PotentialLevelId { get; set; }

        // Trạng thái
        public string Status { get; set; } = string.Empty;
        public int StatusId { get; set; }

        // nhân sự phụ trách
        public string EmployeeName { get; set; } = null!;
        public int EmployeeId { get; set; }

    }
}
