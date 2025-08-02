using MS.Employees.Domain.Entities;
using MS.Employees.Domain.Interfaces;
using BuildingBlocks.EventBus.Interfaces;
using BuildingBlocks.Contracts.Events;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;
using MS.Employees.Application.Commands;
using MassTransit;

public class CrearEmpleadoCommandHandler : IRequestHandler<CrearEmpleadoCommand, Guid>
{
    private readonly IEmpleadoRepository _repo;
    private readonly IEventBus _eventBus;

    public CrearEmpleadoCommandHandler(IEmpleadoRepository repo, IEventBus eventBus)
    {
        _repo = repo;
        _eventBus = eventBus;
    }
   
    public async Task<Guid> Handle(CrearEmpleadoCommand request, CancellationToken cancellationToken)
    {
        var empleado = new Empleado(request.Nombre, request.Cargo);
        await _repo.AddAsync(empleado);
        await _repo.SaveChangesAsync();

      
        var evento = new EmpleadoCreadoIntegrationEvent(empleado.Id, empleado.Nombre, empleado.Cargo);
        await _eventBus.PublishAsync(evento);

        return empleado.Id;
    }
}
