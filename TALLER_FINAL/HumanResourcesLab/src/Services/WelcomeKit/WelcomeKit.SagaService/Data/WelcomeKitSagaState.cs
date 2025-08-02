using MassTransit;
using System;

namespace WelcomeKit.SagaService.Data
{
    public class WelcomeKitSagaState : SagaStateMachineInstance
    {
        public Guid CorrelationId { get; set; }
        public string CurrentState { get; set; } = default!;
        public Guid EmpleadoId { get; set; }
        public DateTime? FechaInicio { get; set; }
        public DateTime? FechaFin { get; set; }
        public byte[]? RowVersion { get; set; }
    }
}
