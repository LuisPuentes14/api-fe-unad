using System;
using System.Collections.Generic;

namespace Cie_co.Domain.EntitiesDataBase;

public partial class DocumentDetail
{
    public long IdDocumentDetail { get; set; }

    public long? IdDocument { get; set; }
    public long IdTypeProductCode { get; set; }

    public string? ProductCode { get; set; }

    public string? ProductName { get; set; }

    public string? ProductDescription { get; set; }

    public string? ProductBrand { get; set; }

    public string? ProductModel { get; set; }

    public long? IdTypeMeasure { get; set; }

    public long? UnitPrice { get; set; }

    public decimal ActuaUnitPrice { get; set; }

    public long? IdTypeCodeActualPrice { get; set; }

    public decimal Quantity { get; set; }

    public decimal TotalTaxes { get; set; }

    public decimal TotalCharges { get; set; }

    public decimal TotalDiscounts { get; set; }

    public decimal TotalPrice { get; set; }

    public string Annotation { get; set; } 

    public string NitMandante { get; set; }

    public string? CreateBy { get; set; }

    public DateTime? CreateDate { get; set; }

    public virtual Document? IdDocumentNavigation { get; set; }

    public virtual TypeMeasure? IdTypeMeasureNavigation { get; set; }

    public virtual ICollection<DocumentDetailCharge> DocumentDetailCharges { get; set; } = new List<DocumentDetailCharge>();

    public virtual ICollection<DocumentDetailDiscount> DocumentDetailDiscounts { get; set; } = new List<DocumentDetailDiscount>();

    public virtual ICollection<DocumentDetailTax> DocumentDetailTaxes { get; set; } = new List<DocumentDetailTax>();

    public virtual TypeCodeActualPrice? IdTypeCodeActualPriceNavigation { get; set; }

    public virtual TypeProductCode? IdTypeProductCodeNavigation { get; set; }

}
