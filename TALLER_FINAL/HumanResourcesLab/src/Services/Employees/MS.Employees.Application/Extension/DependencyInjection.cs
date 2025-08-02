using Microsoft.Extensions.DependencyInjection;
using MS.Employees.Application.EventHandlers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace MS.Employees.Application.Extension
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));

            // Registrar el handler del evento RabbitMQ
            services.AddTransient<EmpleadoCreadoIntegrationEventHandler>();

            // Aquí puedes agregar validaciones, behaviors, mappers, etc.
            return services;
        }
    }
}
