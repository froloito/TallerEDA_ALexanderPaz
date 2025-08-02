using MassTransit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WelcomeKit.SagaService.Saga;

namespace WelcomeKit.PreparationService.Consumers
{
    public class EnviarKitConsumer : IConsumer<EnviarKitCommand>
    {
        public async Task Consume(ConsumeContext<EnviarKitCommand> context)
        {
            // Aquí va la lógica para "enviar el kit" (simulada)
            // Ejemplo: Llamar servicio de envíos, actualizar sistema, etc.

            await Task.Delay(500);

            // Publicar evento KitEnviado para finalizar la saga
            await context.Publish(new KitEnviadoEvent(context.Message.CorrelationId));
        }
    }
}
