using MassTransit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WelcomeKit.SagaService.Saga;

namespace WelcomeKit.SagaService.Consumers
{
    public class PrepararKitConsumer : IConsumer<PrepararKitCommand>
    {
        public async Task Consume(ConsumeContext<PrepararKitCommand> context)
        {
            var empleadoId = context.Message.EmpleadoId;
            // Aquí la lógica para preparar el kit...
            Console.WriteLine($"Preparando kit para empleado {empleadoId}");

            // Luego publicar evento que la saga espera: KitPreparadoEvent
            await context.Publish(new KitPreparadoEvent(empleadoId));
        }
    }
}
