using HaruTestApi.Context.Database;
using HaruTestApi.Core.Exceptions.CommonExceptions;
using HaruTestApi.Customer.Domain;
using Microsoft.EntityFrameworkCore;

namespace HaruTestApi.Customer.Infraestructure
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly AppDBContext _context;

        public CustomerRepository(AppDBContext context) => _context = context;

        public async Task<IEnumerable<CustomerModel>> GetAll()
        {
            return await _context.Customers.ToListAsync();
        }

        public async Task<CustomerModel?> GetById(int id)
        {
            var customer = await _context.Customers.FindAsync(id);

            return customer;
        }
    }
}
