using BuildingBlocks.Contracts.Events;
using BuildingBlocks.EventBus.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WelcomeKit3.Events
{
    public class EmpleadoCreadoEventHandler : IIntegrationEventHandler<EmpleadoCreadoIntegrationEvent>
    {
        private readonly ILogger<EmpleadoCreadoEventHandler> _logger;

        public EmpleadoCreadoEventHandler(ILogger<EmpleadoCreadoEventHandler> logger)
        {
            _logger = logger;
        }

        public Task HandleAsync(EmpleadoCreadoIntegrationEvent @event)
        {
            _logger.LogInformation("Empleado recuperado desde Rabbit Nombre:{Nombre}, cargo: {Cargo}", @event.Nombre, @event.Cargo);

            return Task.CompletedTask;
        }
    }
}
