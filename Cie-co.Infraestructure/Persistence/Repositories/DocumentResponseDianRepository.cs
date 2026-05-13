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
    public class DocumentResponseDianRepository : IDocumentResponseDianRepository
    {
        private readonly CieCoContext _context;

        public DocumentResponseDianRepository(CieCoContext context)
        {
            _context = context;
        }

        public async Task AddAsync(DocumentResponseDian responseDianInvoice)
        {
            await _context.ResponseDianInvoices.AddAsync(responseDianInvoice);
        }
    }
}
