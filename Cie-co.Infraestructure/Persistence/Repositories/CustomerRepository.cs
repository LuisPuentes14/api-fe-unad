using Cie_co.Aplication.Persistence.Repositories;
using Cie_co.Domain.EntitiesDataBase;
using Cie_co.Infraestructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Cie_co.Infraestructure.Persistence.Repositories
{
    public class CustomerRepository : ICustomerRepository
    {

        private readonly CieCoContext _context;

        public CustomerRepository(CieCoContext context)
        {
            _context = context;
        }
        public async Task AddAsync(Customer customer)
        {
           await _context.Customers.AddAsync(customer);
        }

        public async Task DeleteAsync(long id)
        {
            var customer = await GetByIdAsync(id);
            if (customer != null)
            {
                _context.Customers.Remove(customer);
            }
        }

        public async Task<IEnumerable<Customer>> GetAllAsync()
        {
           return await _context.Customers.ToListAsync();
        }

        public async Task<Customer?> GetByDniAsync(string dni)
        {
            return await _context.Customers.FirstOrDefaultAsync (x=> x.Dni == dni);
        }

        public async Task<Customer?> GetByIdAsync(long id)
        {
            return await _context.Customers.FindAsync(id);
        }

        public void Update(Customer customer)
        {
           _context.Customers.Update(customer);
        }
    }
}
