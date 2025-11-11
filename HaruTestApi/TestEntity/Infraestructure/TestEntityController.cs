using HaruTestApi.Customer.Application;
using HaruTestApi.Customer.Domain;
using HaruTestApi.TestEntity.Application;
using Microsoft.AspNetCore.Mvc;
using AppContext = HaruTestApi.Core.Context.AppContext;

namespace HaruTestApi.TestEntity.Infraestructure
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestEntityController : ControllerBase
    {
        private readonly TestEntityUseCases _testEntityUseCases;

        public TestEntityController(AppContext context)
        {
            _testEntityUseCases = new TestEntityUseCases(context);
        }

        [HttpGet("/service")]
        public async Task<ActionResult<string>> TestService()
        {
            var result = await _testEntityUseCases.TestService();
            return Ok(result);
        }

        [HttpGet("/external-service")]
        public async Task<ActionResult<object>> TestExternalService()
        {
            var result = await _testEntityUseCases.TestExternalService();
            return Ok(result);
        }
    }
}
