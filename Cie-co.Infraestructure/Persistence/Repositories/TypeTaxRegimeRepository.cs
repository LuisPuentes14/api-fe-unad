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
    public class TypeTaxRegimeRepository : ITypeTaxRegimeRepository
    {
        private readonly CieCoContext _context;

        public TypeTaxRegimeRepository(CieCoContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }
        public async Task<TypeTaxRegime?> GetByCodeAsync(string code)
        {
            return await _context.TypeTaxRegimes.FirstOrDefaultAsync(x => x.Code == code);
        }
    }
}
