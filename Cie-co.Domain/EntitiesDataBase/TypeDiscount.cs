using System;
using System.Collections.Generic;

namespace Cie_co.Domain.EntitiesDataBase;

public partial class TypeDiscount
{
    public long IdTypeDiscount { get; set; }

    public string? Code { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<DocumentDiscount> InvoiceDiscounts { get; set; } = new List<DocumentDiscount>();
    public virtual ICollection<DocumentDetailDiscount> InvoiceDetailDiscounts { get; set; } = new List<DocumentDetailDiscount>();
}
