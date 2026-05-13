using System;
using System.Collections.Generic;

namespace Cie_co.Domain.EntitiesDataBase;

public partial class RoleUser
{
    public long IdRoleUser { get; set; }

    public string Login { get; set; } = null!;

    public long IdRole { get; set; }

    public string? CreateBy { get; set; }

    public DateTime? CreateDate { get; set; }

    public string? UpdateBy { get; set; }

    public DateTime? UpdateDate { get; set; }

    public virtual Role IdRoleNavigation { get; set; } = null!;

    public virtual User LoginNavigation { get; set; } = null!;
}
