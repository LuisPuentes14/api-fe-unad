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
    public class DocumentXmlRepository : IDocumentXmlRepository
    {
        private readonly CieCoContext _context;

        public DocumentXmlRepository(CieCoContext context)
        {
            _context = context;
        }

        public async Task AddAsync(DocumentXml invoice)
        {
            await _context.DocumentXmls.AddAsync(invoice);
        }

        public async Task<DocumentXml> GetByIdAsync(long id)
        {
           return await _context.DocumentXmls.FindAsync(id);
        }
    }
}
