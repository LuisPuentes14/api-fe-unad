using Cie_co.Domain.EntitiesDataBase;

namespace Cie_co.Aplication.Persistence.Repositories
{
    public interface IBusinessRepository
    {
        Task<Business?> GetByIdAsync(long id);
        Task<Business?> GetByTaxIdAsync(string taxId);
        Task<IEnumerable<Business>> GetAllAsync();
        Task AddAsync(Business business);
        Task UpdateAsync(Business business);
        Task DeleteAsync(long id);
    }
}