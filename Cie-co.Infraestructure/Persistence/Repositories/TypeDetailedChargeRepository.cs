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
    public class TypeDetailedChargeRepository : ITypeDetailedChargeRepository
    {
        private readonly CieCoContext _context;

        public TypeDetailedChargeRepository(CieCoContext context)
        {
            _context = context;
        }
        public async Task<TypeDetailedCharge?> GetByCodeAsync(string code)
        {
            return await _context.TypeDetailedCharges.FirstOrDefaultAsync(x=> x.Code == code);
        }
    }
}
