namespace HaruTestApi.Customer.Domain
{
    public interface ICustomerRepository
    {
        Task<IEnumerable<CustomerModel>> GetAll();
        Task<CustomerModel?> GetById(int id);
    }
}
