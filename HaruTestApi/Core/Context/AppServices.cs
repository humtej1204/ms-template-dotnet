using HaruTestApi.Shared.Domain.Interfaces.Services;

namespace HaruTestApi.Core.Context
{
    public class AppServices
    {
        public IDemoService Demo { get; }
        public AppServices(
            IDemoService demoService
        ) {
            Demo = demoService;
        }
    }
}
