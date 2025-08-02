using BuildingBlocks.Contracts.Events;
using BuildingBlocks.EventBus.Interfaces;
using WelcomeKit3.Events;

namespace WelcomeKit3
{
    public class Worker : BackgroundService
    {
        private readonly ILogger<Worker> _logger;
        private readonly IEventBus _eventBus;


        public Worker(ILogger<Worker> logger, IEventBus eventBus)
        {
            _logger = logger;
            _eventBus = eventBus;
        }
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation(" Registrando suscripción al evento EmpleadoCreadoEvent...");

            await _eventBus.SubscribeAsync<EmpleadoCreadoIntegrationEvent, EmpleadoCreadoEventHandler>();

            _logger.LogInformation(" Suscripción completada. Esperando eventos...");
        }
        /*
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                if (_logger.IsEnabled(LogLevel.Information))
                {
                    _logger.LogInformation("Worker running at: {time}", DateTimeOffset.Now);
                }
                await Task.Delay(1000, stoppingToken);
            }
        }
        */
    }
}
