using HaruTestApi.Shared.Domain.Interfaces.ExternalServices;
using HaruTestApi.Shared.Infrastructure.ExternalServices;

namespace HaruTestApi.Core.DependencyInjection
{
    public static class ExternalServicesDependecyInjection
    {
        public static IServiceCollection AddExternalServices(this IServiceCollection services)
        {
            services.AddHttpClient<IDemoExternalService, DemoExternalService>(client =>
            {
                client.BaseAddress = new Uri("https://jsonplaceholder.typicode.com");
                client.DefaultRequestHeaders.Add("Accept", "application/json");
            });

            return services;
        }
    }
}
