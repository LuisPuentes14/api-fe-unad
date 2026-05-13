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
    public class TypeContributorRepository : ITypeContributorRepository
    {
        private readonly CieCoContext _context;

        public TypeContributorRepository(CieCoContext context)
        {
            _context = context;
        }
        public Task<TypeContributor?> GetByCodeAsync(string code)
        {
            return _context.TypeContributors.FirstOrDefaultAsync(x => x.Code == code);
        }
    }
}
