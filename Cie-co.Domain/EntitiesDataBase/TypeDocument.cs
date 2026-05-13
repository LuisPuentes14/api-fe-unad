using System;
using System.Collections.Generic;

namespace Cie_co.Domain.EntitiesDataBase;

public partial class TypeDocument
{
    public long IdTypeDocument { get; set; }

    public string Name { get; set; } = null!;

    public string? Code { get; set; }

    public virtual ICollection<Document>  Documents { get; set; } = new List<Document>();

    public virtual ICollection<NumberRange> NumberRanges { get; set; } = new List<NumberRange>();
}
