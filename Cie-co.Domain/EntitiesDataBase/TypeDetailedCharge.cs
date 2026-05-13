using System;
using System.Collections.Generic;

namespace Cie_co.Domain.EntitiesDataBase;

public partial class TypeDetailedCharge
{
    public long IdTypeDetailedCharge { get; set; }

    public string? Code { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<DocumentCharge> DocumentCharges { get; set; } = new List<DocumentCharge>();

    public virtual ICollection<DocumentDetailCharge> DocumentDetailCharges { get; set; } = new List<DocumentDetailCharge>();
}
