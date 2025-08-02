using MassTransit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WelcomeKit.PreparationService.Contracts;

namespace WelcomeKit.PreparationService.Consumers
{
    public class PrepararKitConsumer : IConsumer<PrepararKitCommand>
    {
        private readonly ILogger<PrepararKitConsumer> _logger;

        public PrepararKitConsumer(ILogger<PrepararKitConsumer> logger)
        {
            _logger = logger;
        }

        public async Task Consume(ConsumeContext<PrepararKitCommand> context)
        {
            var message = context.Message;

            _logger.LogInformation("🛠️ Preparando kit para EmpleadoId: {EmpleadoId}", message.EmpleadoId);

            // Simulamos el trabajo (preparar kit)
            await Task.Delay(1500); // tiempo simulado

            // Publicamos evento de kit preparado
            await context.Publish(new KitPreparadoEvent(message.EmpleadoId));

            _logger.LogInformation("✅ Kit preparado para EmpleadoId: {EmpleadoId}", message.EmpleadoId);
        }
    }
}
