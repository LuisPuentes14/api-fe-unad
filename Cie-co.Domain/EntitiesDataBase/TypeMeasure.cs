using System;
using System.Collections.Generic;

namespace Cie_co.Domain.EntitiesDataBase;

public partial class TypeMeasure
{
    public long IdTypeMeasure { get; set; }

    public string? Code { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<DocumentDetail> InvoiceDetails { get; set; } = new List<DocumentDetail>();
}
