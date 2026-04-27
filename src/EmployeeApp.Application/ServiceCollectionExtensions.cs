using EmployeeApp.Application.Interfaces;
using EmployeeApp.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace EmployeeApp.Application
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<IEmployeeService, EmployeeService>();
            return services;
        }
    }
}
