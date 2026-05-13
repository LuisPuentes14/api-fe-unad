using System;
using System.Collections.Generic;

namespace Cie_co.Domain.EntitiesDataBase;

public partial class TypeFiscalResponsibility
{
    public long IdTypeFiscalResponsibility { get; set; }

    public string? Code { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Business> Businesses { get; set; } = new List<Business>();

    public virtual ICollection<Customer> Customers { get; set; } = new List<Customer>();
}
