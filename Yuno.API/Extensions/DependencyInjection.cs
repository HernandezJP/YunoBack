using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Yuno.Repository.Abstractions;
using Yuno.Repository.Infrastructure;
using Yuno.Service.Catalagos;

namespace Yuno.API.Extensions
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddProjectDependencies(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddSingleton(
                new DbConnectionFactory(
                    configuration.GetConnectionString("DefaultConnection")!
                )
            );

            services.AddScoped<IRolRepository, RolRepository>();

            services.AddScoped<IRolService, RolService>();

            return services;
        }
    }
}

