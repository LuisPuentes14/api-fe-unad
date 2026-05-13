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
    public class DocumentDetailChargeRepository : IDocumentDetailChargeRepository
    {
        private readonly CieCoContext _context;

        public DocumentDetailChargeRepository(CieCoContext context)
        {
            _context = context;
        }

        public async Task AddAsync(DocumentDetailCharge invoiceDetailCharge)
        {
           await _context.DocumentDetailCharges.AddAsync(invoiceDetailCharge);
        }
    }
}
