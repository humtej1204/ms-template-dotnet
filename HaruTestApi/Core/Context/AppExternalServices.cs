using HaruTestApi.Shared.Domain.Interfaces.ExternalServices;

namespace HaruTestApi.Core.Context
{
    public class AppExternalServices
    {
        public IDemoExternalService Demo { get; }

        public AppExternalServices(
            IDemoExternalService demoExternalService
        ) {
            Demo = demoExternalService;
        }
    }
}
