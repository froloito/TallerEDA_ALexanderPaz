using BuildingBlocks.Contracts.Events;
using MassTransit;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;
using WelcomeKit.SagaService.Data;

namespace WelcomeKit.SagaService.Saga
{
    public class WelcomeKitSagaStateMachine : MassTransitStateMachine<WelcomeKitSagaState>
    {
        private readonly ILogger<WelcomeKitSagaStateMachine> _logger;

        public State KitPreparacionPendiente { get; private set; }
        public State KitEnviado { get; private set; }

        public Event<EmpleadoCreadoIntegrationEvent> EmpleadoCreado { get; private set; }
        public Event<KitPreparadoEvent> KitPreparado { get; private set; }
        public Event<KitEnviadoEvent> KitEnviadoEvent { get; private set; }

        public WelcomeKitSagaStateMachine(ILogger<WelcomeKitSagaStateMachine> logger)
        {
            _logger = logger;

            InstanceState(x => x.CurrentState);

            Event(() => EmpleadoCreado, x =>
            {
                x.CorrelateById(c => c.Message.Id);
                x.InsertOnInitial = true;
                x.SetSagaFactory(c => new WelcomeKitSagaState
                {
                    CorrelationId = c.Message.Id,
                    EmpleadoId = c.Message.Id,
                    FechaInicio = DateTime.UtcNow
                });
            });

            Event(() => KitPreparado, x => x.CorrelateById(c => c.Message.EmpleadoId));
            Event(() => KitEnviadoEvent, x => x.CorrelateById(c => c.Message.EmpleadoId));

            Initially(
                When(EmpleadoCreado)
                    .ThenAsync(async context =>
                    {
                        try
                        {
                            _logger.LogInformation("Saga recibió EmpleadoCreado - CorrelationId: {CorrelationId}, EmpleadoId: {EmpleadoId}",
                                context.Saga.CorrelationId, context.Saga.EmpleadoId);

                            _logger.LogInformation("Evento EmpleadoCreado - Id: {Id}, Nombre: {Nombre}, Cargo: {Cargo}",
                                context.Message.Id, context.Message.Nombre, context.Message.Cargo);

                            // Simula alguna lógica async o simplemente espera 1 ms para ejemplo
                            await Task.Delay(1);
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, "Error procesando evento EmpleadoCreado");
                            throw; // Importante para que MassTransit pueda gestionar el error y redirigir al _error queue
                        }
                    })
                    .Send(new Uri("queue:preparar-kit"), context =>
                        new PrepararKitCommand(context.Saga.CorrelationId, context.Saga.EmpleadoId))
                    .TransitionTo(KitPreparacionPendiente)
            );

            During(KitPreparacionPendiente,
                When(KitPreparado)
                    .Then(context =>
                    {
                        _logger.LogInformation("Saga recibió KitPreparado - EmpleadoId: {EmpleadoId}", context.Saga.EmpleadoId);
                    })
                    .Send(new Uri("queue:enviar-kit"), context =>
                        new EnviarKitCommand(context.Saga.CorrelationId, context.Saga.EmpleadoId))
                    .TransitionTo(KitEnviado)
            );

            During(KitEnviado,
                When(KitEnviadoEvent)
                    .Then(context =>
                    {
                        context.Saga.FechaFin = DateTime.UtcNow;
                        _logger.LogInformation("Saga recibió KitEnviado - EmpleadoId: {EmpleadoId}, FechaFin: {FechaFin}",
                            context.Saga.EmpleadoId, context.Saga.FechaFin);
                    })
                    .Finalize()
            );

            SetCompletedWhenFinalized();
        }
    }

    public record EmpleadoCreadoIntegrationEvent(Guid Id, string Nombre, string Cargo) : IntegrationEvent;
    public record KitPreparadoEvent(Guid EmpleadoId);
    public record KitEnviadoEvent(Guid EmpleadoId);

    public record PrepararKitCommand(Guid CorrelationId, Guid EmpleadoId);
    public record EnviarKitCommand(Guid CorrelationId, Guid EmpleadoId);
}
