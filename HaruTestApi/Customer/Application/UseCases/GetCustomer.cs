using HaruTestApi.Core.Exceptions.CommonExceptions;
using HaruTestApi.Customer.Domain;
using Microsoft.EntityFrameworkCore;
using AppContext = HaruTestApi.Core.Context.AppContext;

namespace HaruTestApi.Customer.Application.use_cases
{
    public class GetCustomer(AppContext context)
    {
        private readonly AppContext _context = context;

        public async Task<IEnumerable<CustomerModel>> GetAllCustomers()
        {
            return await _context.Repositories.Customers.GetAll();
        }

        public async Task<CustomerModel> GetCustomerById(int Id)
        {
            var customer = await _context.Repositories.Customers.GetById(Id);

            if (customer == null) {
                throw new NotFound($"Customer with Id {Id} not Found");
            }

            return customer;
        }
    }
}
