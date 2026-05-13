using Cie_co.Aplication.Persistence.Repositories;
using Cie_co.Domain.EntitiesDataBase;
using Cie_co.Infraestructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cie_co.Infraestructure.Persistence.Repositories
{
    public class TypeOfEnvironmentRepository : ITypeOfEnvironmentRepository
    {

        private readonly CieCoContext _context;

        public TypeOfEnvironmentRepository(CieCoContext context)
        {
            _context = context;
        }

        public async Task<TypeOfEnvironment?> GetByCodeAsync(string code)
        {
            return await _context.TypeOfEnvironments.FirstOrDefaultAsync(X=> X.Code == code);
        }
    }
}
