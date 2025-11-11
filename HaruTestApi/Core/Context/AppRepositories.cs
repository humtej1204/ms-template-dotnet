using HaruTestApi.Customer.Domain;
using static NuGet.Packaging.PackagingConstants;

namespace HaruTestApi.Core.Context
{
    public class AppRepositories
    {
        public ICustomerRepository Customers { get; }

        public AppRepositories(
            ICustomerRepository customerRepository
        )
        {
            Customers = customerRepository;
        }
    }
}
