namespace CRM.Application.Dtos.Project
{
    public class ProductDto
    {
        public int ProductId { get; set; }

        public string? ProductCode { get; set; }

        public string ProductName { get; set; } = null!;

        public string? ProductAddress { get; set; }

        public int? ProductNumber { get; set; }

        public decimal? ProductArea { get; set; }

        public decimal? ProductPrice { get; set; }

        public DateTime? CreateDate { get; set; }

        public string? CreateBy { get; set; }

        public int ProductTypeId { get; set; }

        public int? ProjectId { get; set; }

        public int ProductStatusId { get; set; }
    }
}
