using System;
using System.Collections.Generic;

namespace Cie_co.Domain.EntitiesDataBase;

public partial class Certificate
{
    public long IdCertificate { get; set; }

    public long? IdBusiness { get; set; }

    public byte[]? Certificate1 { get; set; }

    public string? Password { get; set; }

    public DateTime? StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    public string? CreateBy { get; set; }

    public DateTime? CreateDate { get; set; }

    public string? UpdateBy { get; set; }

    public DateTime? UpdateDate { get; set; }

    public virtual Business? IdBusinessNavigation { get; set; }
}
