using Cie_co.Domain.EntitiesDataBase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cie_co.Aplication.Persistence.Repositories
{
    public interface ICustomerRepository
    {
        Task<Customer?> GetByIdAsync(long id);
        Task<Customer?> GetByDniAsync(string dni);
        Task<IEnumerable<Customer>> GetAllAsync();
        Task AddAsync(Customer customer);
        void Update(Customer customer);
        Task DeleteAsync(long id);
    }
}
