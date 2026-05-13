using Cie_co.Aplication.Persistence.Repositories;
using Cie_co.Domain.EntitiesDataBase;
using Cie_co.Infraestructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;


namespace Cie_co.Infraestructure.Persistence.Repositories
{
    public class TypeOperationInvoiceRepository : ITypeOperationInvoiceRepository
    {
        private readonly CieCoContext _context;

        public TypeOperationInvoiceRepository(CieCoContext context)
        {
            _context = context;
        }
        public Task<TypeOperationInvoice?> GetByCodeAsync(string code)
        {
           return _context.TypeOperationInvoices.FirstOrDefaultAsync(x => x.Code == code);
        }
    }
}
