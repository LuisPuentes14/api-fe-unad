using Cie_co.Aplication.Persistence.Repositories;
using Cie_co.Domain.EntitiesDataBase;
using Cie_co.Infraestructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Cie_co.Infraestructure.Persistence.Repositories
{
    public class BusinessRepository : IBusinessRepository
    {
        private readonly CieCoContext _context;

        public BusinessRepository(CieCoContext context)
        {
            _context = context;
        }

        public async Task<Business?> GetByIdAsync(long id)
        {
            return await _context.Businesses.FindAsync(id);
        }

        public async Task<IEnumerable<Business>> GetAllAsync()
        {
            return await _context.Businesses.ToListAsync();
        }

        public async Task AddAsync(Business business)
        {
            await _context.Businesses.AddAsync(business);           
        }

        public async Task UpdateAsync(Business business)
        {
            _context.Businesses.Update(business);           
        }

        public async Task DeleteAsync(long id)
        {
            var business = await GetByIdAsync(id);
            if (business != null)
            {
                _context.Businesses.Remove(business);              
            }
        }

        public async Task<Business?> GetByTaxIdAsync(string taxId)
        {
            return await _context.Businesses.FirstOrDefaultAsync(x => x.TaxId == taxId);
        }
    }
}