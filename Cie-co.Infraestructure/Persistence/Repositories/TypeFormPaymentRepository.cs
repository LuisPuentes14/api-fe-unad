using Cie_co.Aplication.Persistence.Repositories;
using Cie_co.Domain.EntitiesDataBase;
using Cie_co.Infraestructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;


namespace Cie_co.Infraestructure.Persistence.Repositories
{
    public class TypeFormPaymentRepository : ITypeFormPaymentRepository
    {
        private readonly CieCoContext _context;

        public TypeFormPaymentRepository(CieCoContext context)
        {
            _context = context;
        }

        public Task<TypeFormPayment?> GetByCodeAsync(string code)
        {
            return _context.TypeFormPayments.FirstOrDefaultAsync(x=> x.Code == code);
        }
    }
}
