using MassTransit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WelcomeKit.SagaService.Saga;

namespace WelcomeKit.SagaService.Consumers
{
    public class EnviarKitConsumer : IConsumer<EnviarKitCommand>
    {
        public async Task Consume(ConsumeContext<EnviarKitCommand> context)
        {
            var empleadoId = context.Message.EmpleadoId;
            // Lógica para enviar el kit...
            Console.WriteLine($"Enviando kit para empleado {empleadoId}");

            // Publicar evento KitEnviadoEvent para que la saga avance
            await context.Publish(new KitEnviadoEvent(empleadoId));
        }
    }
}
