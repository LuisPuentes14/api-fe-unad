using System;
using System.Collections.Generic;

namespace Cie_co.Domain.EntitiesDataBase;

public partial class DocumentDiscount
{
    public long IdDocumentDiscount { get; set; }

    public long? IdDocument { get; set; }

    public long? IdTypeDiscount { get; set; }

    public decimal Percentage { get; set; }

    public decimal Amount { get; set; }

    public decimal DiscountBase { get; set; }

    public string? Reason { get; set; }

    public string? CreateBy { get; set; }

    public DateTime? CreateDate { get; set; }

    public virtual Document? IdDocumentNavigation { get; set; }

    public virtual TypeDiscount? IdTypeDiscountNavigation { get; set; }
}
