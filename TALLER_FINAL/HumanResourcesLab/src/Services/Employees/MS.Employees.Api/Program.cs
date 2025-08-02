using MS.Employees.Application.Extension;
using MS.Employees.Infrastructure.Extension;
using BuildingBlocks.EventBus.Interfaces;
using BuildingBlocks.Contracts.Events;
using MS.Employees.Application.EventHandlers;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddRabbitMqEventBus(builder.Configuration);

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplication();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();

// Suscribir eventos al arrancar
using (var scope = app.Services.CreateScope())
{
    var eventBus = scope.ServiceProvider.GetRequiredService<IEventBus>();
    await eventBus.SubscribeAsync<EmpleadoCreadoIntegrationEvent, EmpleadoCreadoIntegrationEventHandler>();
}

app.Run();
