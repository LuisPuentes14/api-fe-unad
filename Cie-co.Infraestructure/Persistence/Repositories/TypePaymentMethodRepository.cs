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
    public class TypePaymentMethodRepository : ITypePaymentMethodRepository
    {

        private readonly CieCoContext _context;

        public TypePaymentMethodRepository(CieCoContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public Task<TypePaymentMethod?> GetByCodeAsync(string code)
        {
           return _context.TypePaymentMethods.FirstOrDefaultAsync(x => x.Code == code);
        }
    }
}
