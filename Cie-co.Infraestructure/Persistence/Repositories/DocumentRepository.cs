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
    public class DocumentRepository : IDocumentRepository
    {
        private readonly CieCoContext _context;

        public DocumentRepository(CieCoContext context)
        {
            _context = context;
        }
        public async Task AddAsync(Document invoice)
        {
            await _context.Documents.AddAsync(invoice);
        }

        public async Task<Document> GetByIdBussinesAndNumberAndCufeAsync(long idBussine, string number, string cufe)
        {
            return await _context.Documents
               .Include(x => x.IdTypeDocumentNavigation)
                .Where(
               x => x.IdBusiness == idBussine &&
               x.Number == number &&
               x.CufeCude == cufe
               )
                .FirstOrDefaultAsync();
        }

        public async Task<Document> GetByIdBussinesAndNumberAsync(long idBussine, string number)
        {
            return await _context.Documents
                .Include(x => x.IdTypeDocumentNavigation)
                 .Where(
                x => x.IdBusiness == idBussine &&
                x.Number == number
                )
                 .FirstOrDefaultAsync();
        }
    }
}
