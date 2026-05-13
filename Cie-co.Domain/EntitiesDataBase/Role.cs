using System;
using System.Collections.Generic;

namespace Cie_co.Domain.EntitiesDataBase;

public partial class Role
{
    public long IdRole { get; set; }

    public long? IdBusiness { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();

    public virtual ICollection<RoleUser> RoleUsers { get; set; } = new List<RoleUser>();
}
