using HaruTestApi.Context;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using HaruTestApi.Customer.Domain;
using HaruTestApi.Customer.Application;
using AppContext = HaruTestApi.Core.Context.AppContext;

namespace HaruTestApi.Customer.Infraestructure
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        private readonly CustomerUseCases _customerUseCases;

        public CustomerController(AppContext context) {
            _customerUseCases = new CustomerUseCases(context);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CustomerModel>>> GetCustomers()
        {
            var result = await _customerUseCases.GetAllCustomers();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CustomerModel>> GetCustomerById(int id)
        {
            var result = await _customerUseCases.GetCustomerById(id);
            return Ok(result);
        }
    }
}
