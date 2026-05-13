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
    public class TypeFiscalResponsibilityRepository : ITypeFiscalResponsibilityRepository
    {
        private readonly CieCoContext _context;

        public TypeFiscalResponsibilityRepository(CieCoContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<TypeFiscalResponsibility?> GetByCodeAsync(string code)
        {
            return await _context.TypeFiscalResponsibilities.FirstOrDefaultAsync(x => x.Code == code);
        }

    }
}
