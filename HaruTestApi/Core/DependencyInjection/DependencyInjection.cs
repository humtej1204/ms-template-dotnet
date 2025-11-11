using HaruTestApi.Core.Context;
using HaruTestApi.Customer.Domain;
using HaruTestApi.Customer.Infraestructure;
using HaruTestApi.Context.Database;
using Microsoft.EntityFrameworkCore;
using HaruTestApi.Shared.Infrastructure.Services;
using HaruTestApi.Shared.Domain.Interfaces.Services;

namespace HaruTestApi.Core.DependencyInjection
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplicationDependencies(this IServiceCollection services, IConfiguration configuration)
        {
            // 🔹 EF Contexts
            services.AddDbContext<AppDBContext>(opt =>
                opt.UseSqlServer(configuration.GetConnectionString("Connection")));

            // 🔹 Repositories
            services.AddScoped<ICustomerRepository, CustomerRepository>();

            // 🔹 Services
            services.AddScoped<IDemoService, DemoService>();

            // 🔹 ExternalServices
            services.AddExternalServices();

            // 🔹 Facades
            services.AddScoped<AppRepositories>();
            services.AddScoped<AppServices>();
            services.AddScoped<AppExternalServices>();

            // 🔹 Global AppContext
            services.AddScoped<Context.AppContext>();

            return services;
        }
    }
}
