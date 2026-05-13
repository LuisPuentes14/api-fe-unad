using System;
using System.Collections.Generic;

namespace Cie_co.Domain.EntitiesDataBase;

public partial class RolePermission
{
    public long IdRolePermission { get; set; }

    public long IdRole { get; set; }

    public long IdPermission { get; set; }

    public long IdWebModule { get; set; }

    public string? CreateBy { get; set; }

    public DateTime? CreateDate { get; set; }

    public string? UpdateBy { get; set; }

    public DateTime? UpdateDate { get; set; }

    public virtual Permission IdPermissionNavigation { get; set; } = null!;

    public virtual Role IdRoleNavigation { get; set; } = null!;

    public virtual WebModule IdWebModuleNavigation { get; set; } = null!;
}
