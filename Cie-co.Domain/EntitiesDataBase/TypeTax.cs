using System;
using System.Collections.Generic;

namespace Cie_co.Domain.EntitiesDataBase;

public partial class TypeTax
{
    public long IdTypeTax { get; set; }

    public string? Code { get; set; }

    public string Name { get; set; } = null!;

    public decimal Percentage { get; set; }

    public string? Description { get; set; }

    public bool? IsTaxWithholding { get; set; } = false;

    public virtual ICollection<DocumentDetailTax> InvoiceDetailTaxes { get; set; } = new List<DocumentDetailTax>();
    public virtual ICollection<DocumentTax> DocumentTaxes { get; set; } = new List<DocumentTax>();
}
