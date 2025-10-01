using System;
using System.Collections.Generic;

namespace CRM.Domain.Models;

public partial class PaymentOption
{
    public int PaymentOptionId { get; set; }

    public string PaymentOptionCode { get; set; } = null!;

    public string PaymentOptionName { get; set; } = null!;

    public virtual ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
}
