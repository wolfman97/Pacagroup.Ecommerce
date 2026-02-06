using System.Reflection;
using Microsoft.Extensions.DependencyInjection;
using Pacagroup.Ecommerce.Application.Interface;
using Pacagroup.Ecommerce.Transversal.Common;

namespace Pacagroup.Ecommerce.Application.Main
{
    public static class ConfigureServices
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddScoped<ICustomersApplication, CustomersApplication>();
            services.AddScoped<IAuthApplication, AuthApplication>();
            services.AddScoped<IJwtService, JwtService>();
            services.AddAutoMapper(Assembly.GetExecutingAssembly());
            

            return services;
        }
    }
}
