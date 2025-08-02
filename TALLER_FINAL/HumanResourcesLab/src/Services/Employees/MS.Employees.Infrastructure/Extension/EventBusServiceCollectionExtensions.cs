using BuildingBlocks.EventBus.Interfaces;
using BuildingBlocks.EventBus.RabbitMQ;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MS.Employees.Infrastructure.Extension
{
    public static class EventBusServiceCollectionExtensions
    {
        public static IServiceCollection AddRabbitMqEventBus(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddSingleton<IEventBus>(sp =>
            {
                // sp es IServiceProvider
                return new RabbitMqEventBus(
                    hostName: configuration["RabbitMQ:HostName"],
                    userName: configuration["RabbitMQ:UserName"],
                    password: configuration["RabbitMQ:Password"],
                    exchangeName: configuration["RabbitMQ:ExchangeName"],
                    queueName: configuration["RabbitMQ:QueueName"],
                    serviceProvider: sp 
                );
            });

            return services;
        }
    }
}
