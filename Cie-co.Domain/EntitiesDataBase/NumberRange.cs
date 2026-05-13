using System;
using System.Collections.Generic;

namespace Cie_co.Domain.EntitiesDataBase;

public partial class NumberRange
{
    public long IdNumberRange { get; set; }

    public long IdBusiness { get; set; }

    public string? TechnicalKey { get; set; }

    public string? ResolutionNumber { get; set; }

    public DateTime? ResolutionDate { get; set; }

    public DateTime? StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    public string Prefix { get; set; } = null!;

    public long StartNumber { get; set; }

    public long EndNumber { get; set; }

    public long CurrentNumber { get; set; }

    public long IdTypeDocument { get; set; }

    public DateTime? RegisterDate { get; set; }

    public DateTime? UpdatedDate { get; set; }

    public string? CreateBy { get; set; }

    public string? UpdatedBy { get; set; }

    public virtual Business IdBusinessNavigation { get; set; } = null!;

    public virtual TypeDocument IdTypeDocumentNavigation { get; set; } = null!;
}
