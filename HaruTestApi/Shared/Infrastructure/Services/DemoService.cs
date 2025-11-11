using HaruTestApi.Shared.Domain.Interfaces.Services;
using HaruTestApi.Shared.Infrastructure.ExternalServices;
using System.Net.Http;

namespace HaruTestApi.Shared.Infrastructure.Services
{
    public class DemoService : IDemoService
    {
        private readonly ILogger<DemoService> _logger;

        public DemoService(ILogger<DemoService> logger)
        {
            _logger = logger;
        }

        public async Task<string> GetDemoMessage()
        {
            return "Demo MESSAGE";
        }
    }
}
