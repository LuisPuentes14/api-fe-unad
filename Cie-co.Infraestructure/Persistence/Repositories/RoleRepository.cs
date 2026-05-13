using Cie_co.Aplication.Persistence.Repositories;
using Cie_co.Domain.EntitiesDataBase;
using Cie_co.Infraestructure.Persistence.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cie_co.Infraestructure.Persistence.Repositories
{
    public class RoleRepository : IRoleRepository
    {

        private readonly CieCoContext _context;

        public RoleRepository(CieCoContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public IEnumerable<Role> GetAllRoles()
        {
            return _context.Roles;
        }

        public Role CreateRole(Role role)
        {
            if (role == null)
            {
                throw new ArgumentNullException(nameof(role));
            }
            _context.Roles.Add(role);          
            return role;
        }

    }
}
