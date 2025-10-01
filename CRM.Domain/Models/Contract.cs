using System;
using System.Collections.Generic;

namespace CRM.Domain.Models;

public partial class Contract
{
    public int ContractId { get; set; }

    public string? ContractCode { get; set; }

    public string ContractName { get; set; } = null!;

    public string? ContractDescription { get; set; }

    public DateOnly ContractStartDate { get; set; }

    public DateOnly ContractEndDate { get; set; }

    public DateTime? CreateDate { get; set; }

    public string? CreateBy { get; set; }

    public int? DaysRemaining { get; set; }

    public int CustomerId { get; set; }

    public int ContractTypeId { get; set; }

    public int ContractStageId { get; set; }

    public int EmployeeId { get; set; }

    public virtual ICollection<ContractItem> ContractItems { get; set; } = new List<ContractItem>();

    public virtual ContractStage ContractStage { get; set; } = null!;

    public virtual ContractType ContractType { get; set; } = null!;

    public virtual Customer Customer { get; set; } = null!;

    public virtual Employee Employee { get; set; } = null!;

    public virtual ICollection<InstallmentSchedule> InstallmentSchedules { get; set; } = new List<InstallmentSchedule>();

    public virtual ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
}
