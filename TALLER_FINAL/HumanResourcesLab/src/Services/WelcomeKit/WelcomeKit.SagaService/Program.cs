using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using WelcomeKit.SagaService;
using WelcomeKit.SagaService.Data;
using WelcomeKit.SagaService.Saga;

var builder = Host.CreateApplicationBuilder(args);

// EF Core - configuración de la base de datos para saga persistence
builder.Services.AddDbContext<WelcomeKitSagaDbContext>(opts =>
    opts.UseSqlServer("Server=localhost,1433;Database=EmpleadosDb;User Id=sa;Password=YourStrong@Passw0rd;TrustServerCertificate=true;"));

// MassTransit + Saga
builder.Services.AddMassTransit(x =>
{
    // Registrar StateMachine y repositorio con EF
    x.AddSagaStateMachine<WelcomeKitSagaStateMachine, WelcomeKitSagaState>()
        .EntityFrameworkRepository(r =>
        {
            r.AddDbContext<WelcomeKitSagaDbContext, WelcomeKitSagaDbContext>((sp, b) =>
            {
                b.UseSqlServer("Server=localhost,1433;Database=EmpleadosDb;User Id=sa;Password=YourStrong@Passw0rd;TrustServerCertificate=true;");
            });
        });

    // Configuración RabbitMQ
    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host("localhost", "/", h =>
        {
            h.Username("admin");
            h.Password("admin123");
        });

        cfg.ReceiveEndpoint("EmpleadoServiceQueue", e =>
        {
            // ¡Quitamos el Bind manual para evitar conflicto de tipo exchange!
            // e.Bind("BuildingBlocks.Contracts.Events", s => s.ExchangeType = "fanout");

            e.ConfigureSaga<WelcomeKitSagaState>(context);
        });
    });
});

// Configurar logging para consola con nivel Debug para ver los logs de la saga
builder.Services.AddLogging(logging =>
{
    logging.AddConsole();
    logging.SetMinimumLevel(LogLevel.Debug);
});

// Registrar el worker para mantener el host corriendo
builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run();
