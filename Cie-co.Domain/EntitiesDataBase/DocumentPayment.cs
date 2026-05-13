using System;
using System.Collections.Generic;

namespace Cie_co.Domain.EntitiesDataBase;

public partial class DocumentPayment
{
    public long IdDocumentPayment { get; set; }

    public long? IdDocument { get; set; }

    public long? IdTypeFormPayment { get; set; }

    public long? IdTypePaymentMethods { get; set; }

    public decimal? PaidAmount { get; set; }

    public string? CreateBy { get; set; }

    public DateTime? CreateDate { get; set; }

    public string Identifier { get; set; } = "NP" + DateTime.Now.Ticks.ToString();

    public virtual Document? IdDocumentNavigation { get; set; }

    public virtual TypeFormPayment? IdTypeFormPaymentNavigation { get; set; }

    public virtual TypePaymentMethod? IdTypePaymentMethodsNavigation { get; set; }
}
