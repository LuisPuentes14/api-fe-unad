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
    public class DocumentPDFRepository : IDocumentPDFRepository
    {
        private readonly CieCoContext _context;

        public DocumentPDFRepository(CieCoContext context)
        {
            _context = context;
        }
        public async Task AddAsync(DocumentPDF documentPDF)
        {
           await  _context.DocumentPDFs.AddAsync(documentPDF);
        }

        public async Task<DocumentPDF> GetByIdAsync(long id)
        {
           return await _context.DocumentPDFs.FindAsync(id);
        }
    }
}
