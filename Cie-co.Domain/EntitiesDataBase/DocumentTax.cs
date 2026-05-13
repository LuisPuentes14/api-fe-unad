using System;
using System.Collections.Generic;

namespace Cie_co.Domain.EntitiesDataBase;

public partial class DocumentTax
{
    public long IdDocumentTax { get; set; }

    public long? IdDocument { get; set; }

    public long? IdTypeTax { get; set; }

    public decimal Percentage { get; set; }

    public decimal Amount { get; set; }

    public decimal TaxBase { get; set; }

    public string? CreateBy { get; set; }

    public DateTime? CreateDate { get; set; }

    public decimal PerUnit { get; set; }

    public virtual Document? IdDocumentNavigation { get; set; }

    public virtual TypeTax? IdTypeTaxNavigation { get; set; }
}
