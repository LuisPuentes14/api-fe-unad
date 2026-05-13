using System;
using System.Collections.Generic;

namespace Cie_co.Domain.EntitiesDataBase;

public partial class DocumentDetailTax
{
    public long IdDocumentDetailTax { get; set; }

    public long? IdDocumentDetail { get; set; }

    /// <summary>
    /// Tipo de impuesto.
    /// </summary>
    public long? IdTypeTax { get; set; }

    /// <summary>
    /// Porcentaje del impuesto.
    /// </summary>
    public decimal Percentage { get; set; }

    /// <summary>
    /// Monto total de importe.
    /// </summary>
    public decimal Amount { get; set; }

    /// <summary>
    /// Base imponible del impuesto.
    /// </summary>
    public decimal TaxBase { get; set; }

    /// <summary>
    /// Indicar cuando Porcentaje y Base imponible sean igual a 0.
    /// </summary>
    public decimal PerUnit { get; set; }

    public string? CreateBy { get; set; }

    public DateTime? CreateDate { get; set; }

    public virtual DocumentDetail? IdDocumentDetailNavigation { get; set; }

    public virtual TypeTax? IdTypeTaxNavigation { get; set; }
}
