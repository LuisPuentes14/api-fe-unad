using Cie_co.Aplication.Persistence.Repositories;
using Cie_co.Domain.EntitiesDataBase;
using Cie_co.Infraestructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Cie_co.Infraestructure.Persistence.Repositories
{
    public class TypeDiscountRepository : ITypeDiscountRepository
    {

        private readonly CieCoContext _context;

        public TypeDiscountRepository(CieCoContext context)
        {
            _context = context;
        }

        public Task<TypeDiscount?> GetByCodeAsync(string code)
        {
           return _context.TypeDiscounts.FirstOrDefaultAsync(x=> x.Code == code);
        }
    }
}
