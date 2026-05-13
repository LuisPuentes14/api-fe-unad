using System;
using System.Collections.Generic;

namespace Cie_co.Domain.EntitiesDataBase;

public partial class User
{
    public long IdUser { get; set; }

    public long? IdBusiness { get; set; }

    public string FullName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Login { get; set; } = null!;

    public string Password { get; set; } = null!;

    public bool? ResetPassword { get; set; }

    public bool? Active { get; set; }

    public int? Attempts { get; set; }

    public DateTime? PasswordExpirationDate { get; set; }

    public bool? DoubleFactorEnabled { get; set; }

    public string? DoubleFactorCode { get; set; }

    public string? CreateBy { get; set; }

    public DateTime? CreateDate { get; set; }

    public string? UpdateBy { get; set; }

    public DateTime? UpdateDate { get; set; }

    public virtual ICollection<RoleUser> RoleUsers { get; set; } = new List<RoleUser>();
}
