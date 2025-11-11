using HaruTestApi.Customer.Application.use_cases;
using HaruTestApi.Customer.Domain;
using AppContext = HaruTestApi.Core.Context.AppContext;

namespace HaruTestApi.Customer.Application
{
    public class CustomerUseCases(AppContext context)
    {
        private readonly GetCustomer _getCustomer = new GetCustomer(context);

        public async Task<IEnumerable<CustomerModel>> GetAllCustomers() {
            return await _getCustomer.GetAllCustomers();
        }

        public async Task<CustomerModel> GetCustomerById(int Id)
        {
            return await _getCustomer.GetCustomerById(Id);
        }
    }
}
