using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using WelcomeKit.SagaService;
using WelcomeKit.SagaService.Data;
using WelcomeKit.SagaService.Saga;

var builder = Host.CreateApplicationBuilder(args);

// Configurar EF Core para persistencia de saga
builder.Services.AddDbContext<WelcomeKitSagaDbContext>(opts =>
    opts.UseSqlServer("Server=localhost,1433;Database=EmpleadosDb;User Id=sa;Password=YourStrong@Passw0rd;TrustServerCertificate=true;"));

// Configurar MassTransit con saga y RabbitMQ
builder.Services.AddMassTransit(x =>
{
    // Registrar state machine y repositorio EF para saga
    x.AddSagaStateMachine<WelcomeKitSagaStateMachine, WelcomeKitSagaState>()
        .EntityFrameworkRepository(r =>
        {
            r.AddDbContext<WelcomeKitSagaDbContext, WelcomeKitSagaDbContext>((sp, b) =>
            {
                b.UseSqlServer("Server=localhost,1433;Database=EmpleadosDb;User Id=sa;Password=YourStrong@Passw0rd;TrustServerCertificate=true;");
            });
        });

    // Configurar transporte RabbitMQ
    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host("localhost", "/", h =>
        {
            h.Username("admin");
            h.Password("admin123");
        });

        // Recibir mensajes en esta cola
        cfg.ReceiveEndpoint("EmpleadoServiceQueue", e =>
        {
            // Bindear el exchange correcto para recibir eventos publicados
            e.Bind("BuildingBlocks.Contracts.Events", s => s.ExchangeType = "topic");

            // Configurar saga para consumir mensajes
            e.ConfigureSaga<WelcomeKitSagaState>(context);
        });
    });
});

// Logging para consola en nivel Debug para ver detalles
builder.Services.AddLogging(logging =>
{
    logging.AddConsole();
    logging.SetMinimumLevel(LogLevel.Debug);
});

// Registrar worker para que el host se mantenga corriendo
builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run();
