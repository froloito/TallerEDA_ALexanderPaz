using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MS.Employees.Domain.Interfaces;
using MS.Employees.Infrastructure.Context;
using MS.Employees.Infrastructure.Repositories;

namespace MS.Employees.Infrastructure.Extension
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<EmployeeDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

            services.AddScoped<IEmpleadoRepository, EmpleadoRepository>();

            // MassTransit + RabbitMQ
            services.AddMassTransit(x =>
            {
                x.SetKebabCaseEndpointNameFormatter();

                x.UsingRabbitMq((context, cfg) =>
                {
                    var host = configuration["RabbitMQ:HostName"];
                    var username = configuration["RabbitMQ:UserName"];
                    var password = configuration["RabbitMQ:Password"];

                    if (string.IsNullOrEmpty(host))
                        throw new Exception("RabbitMQ host is not configured.");

                    cfg.Host(host, "/", h =>
                    {
                        h.Username(username);
                        h.Password(password);
                    });
                });
            });

            return services;
        }
    }
}
