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
    public class DocumentDiscountRepository : IDocumentDiscountRepository
    {
        private readonly CieCoContext _context;

        public DocumentDiscountRepository(CieCoContext context)
        {
            _context = context;
        }
        public async Task AddAsync(DocumentDiscount documentDiscount)
        {
            await _context.DocumentDiscounts.AddAsync(documentDiscount);
        }
    }
}
