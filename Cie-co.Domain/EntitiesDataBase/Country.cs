using System;
using System.Collections.Generic;

namespace Cie_co.Domain.EntitiesDataBase;

public partial class Country
{
    public long IdCountry { get; set; }

    public string Code { get; set; } = null!;

    public string Name { get; set; } = null!;

    public virtual ICollection<Business> Businesses { get; set; } = new List<Business>();

    public virtual ICollection<Customer> Customers { get; set; } = new List<Customer>();
}
