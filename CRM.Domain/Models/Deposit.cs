using System;
using System.Collections.Generic;

namespace CRM.Domain.Models;

public partial class Deposit
{
    public int DepositId { get; set; }

    public string? DepositCode { get; set; }

    public DateTime? CreateDate { get; set; }

    public string? CreateBy { get; set; }

    public int? CustomerId { get; set; }

    public int? ProductId { get; set; }

    public decimal? DepositCost { get; set; }

    public string? Description { get; set; }

    public virtual Customer? Customer { get; set; }

    public virtual Product? Product { get; set; }
}
