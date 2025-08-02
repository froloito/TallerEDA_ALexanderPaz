using BuildingBlocks.Contracts.Events;
using BuildingBlocks.EventBus.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MS.Employees.Application.EventHandlers
{
    public class EmpleadoCreadoIntegrationEventHandler : IIntegrationEventHandler<EmpleadoCreadoIntegrationEvent>
    {
        public Task HandleAsync(EmpleadoCreadoIntegrationEvent @event)
        {
            // Aquí defines qué hacer cuando llegue el evento
            // Ejemplo: escribir en log, enviar email, etc.
            Console.WriteLine($"Empleado creado: {@event.Nombre}, Cargo: {@event.Cargo}");
            return Task.CompletedTask;
        }
    }
}
