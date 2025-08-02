using MassTransit;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using WelcomeKit.PreparationService.Consumers;
using WelcomeKit.SagaService.Saga; // Para PrepararKitCommand, KitPreparadoEvent

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddMassTransit(x =>
{
    x.AddConsumer<PrepararKitConsumer>();

    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host("localhost", "/", h =>
        {
            h.Username("admin");
            h.Password("admin123");
        });

        cfg.ReceiveEndpoint("preparar-kit", e =>
        {
            e.ConfigureConsumer<PrepararKitConsumer>(context);

            // Si quieres, puedes Bindear el exchange de eventos para escuchar otros eventos si es necesario
            // e.Bind("BuildingBlocks.Contracts.Events");
        });
    });
});

var app = builder.Build();
app.Run();
