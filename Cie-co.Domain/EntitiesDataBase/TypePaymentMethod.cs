using System;
using System.Collections.Generic;

namespace Cie_co.Domain.EntitiesDataBase;

public partial class TypePaymentMethod
{
    public long IdTypePaymentMethods { get; set; }

    public string? Code { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<DocumentPayment> PaymentInvoices { get; set; } = new List<DocumentPayment>();
}
