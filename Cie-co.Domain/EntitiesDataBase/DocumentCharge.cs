using System;
using System.Collections.Generic;

namespace Cie_co.Domain.EntitiesDataBase;

public partial class DocumentCharge
{
    public long IdDocumentCharge { get; set; }

    public long? IdDocument { get; set; }

    public long? IdTypeDetailedCharge { get; set; }

    public decimal Percentage { get; set; }

    public decimal Amount { get; set; }

    public decimal ChargeBase { get; set; }

    public string? CreateBy { get; set; }

    public DateTime? CreateDate { get; set; }

    public virtual Document? IdDocumentNavigation { get; set; }

    public virtual TypeDetailedCharge? IdTypeDetailedChargeNavigation { get; set; }
}
