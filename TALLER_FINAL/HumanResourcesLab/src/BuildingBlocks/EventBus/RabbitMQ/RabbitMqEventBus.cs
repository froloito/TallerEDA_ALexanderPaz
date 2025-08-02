using System;
using System.Text;
using System.Text.Json;
using BuildingBlocks.EventBus.Interfaces;
using System.Threading.Tasks;
using RabbitMQ.Client;
using BuildingBlocks.Contracts.Events;
using RabbitMQ.Client.Events;
using Microsoft.Extensions.DependencyInjection;

namespace BuildingBlocks.EventBus.RabbitMQ
{
    public class RabbitMqEventBus : IEventBus, IDisposable
    {
        private readonly IConnection _connection;
        private readonly IModel _channel;
        private readonly string _exchangeName;
        private readonly string _queueName;
        private readonly IServiceProvider _serviceProvider;
        private bool _consumerRegistered;

        public RabbitMqEventBus(string hostName, string userName, string password, string exchangeName, string queueName, IServiceProvider serviceProvider)
        {
            _exchangeName = exchangeName;
            _queueName = queueName;
            _serviceProvider = serviceProvider;

            var factory = new ConnectionFactory
            {
                HostName = hostName,
                UserName = userName,
                Password = password
            };

            _connection = factory.CreateConnection();
            _channel = _connection.CreateModel();

            _channel.ExchangeDeclare(_exchangeName, ExchangeType.Topic, durable: true);
            _channel.QueueDeclare(_queueName, durable: true, exclusive: false, autoDelete: false);
        }

        public async Task PublishAsync<T>(T @event) where T : IntegrationEvent
        {
            var eventName = typeof(T).Name;
            var message = JsonSerializer.Serialize(@event);
            var body = Encoding.UTF8.GetBytes(message);

            var properties = _channel.CreateBasicProperties();
            properties.Persistent = true; // Ensure the message is persistent.
            properties.MessageId = @event.Id.ToString(); // Set the message ID.
            properties.Timestamp = new AmqpTimestamp(DateTimeOffset.UtcNow.ToUnixTimeSeconds());

            _channel.BasicPublish(
                exchange: _exchangeName,
                routingKey: eventName,
                basicProperties: properties,
                body: body);

            await Task.CompletedTask;
        }

        public async Task SubscribeAsync<T, THandler>()
            where T : IntegrationEvent
            where THandler : IIntegrationEventHandler<T>
        {
            var eventName = typeof(T).Name;
            _channel.QueueBind(queue: _queueName, exchange: _exchangeName, routingKey: eventName);

            if (!_consumerRegistered)
            {
                var consumer = new EventingBasicConsumer(_channel);
                consumer.Received += async (_, ea) =>
                {
                    var routingKey = ea.RoutingKey;
                    if (routingKey == eventName)
                    {
                        var body = ea.Body.ToArray();
                        var message = Encoding.UTF8.GetString(body);
                        var integrationEvent = JsonSerializer.Deserialize<T>(message);
                        if (integrationEvent != null)
                        {
                            using var scope = _serviceProvider.CreateScope();
                            var handler = scope.ServiceProvider.GetRequiredService<THandler>();
                            await handler.HandleAsync(integrationEvent);
                        }
                    }
                    _channel.BasicAck(ea.DeliveryTag, false);
                };
                _channel.BasicConsume(queue: _queueName, autoAck: false, consumer: consumer);
                _consumerRegistered = true;
            }
            await Task.CompletedTask;
        }

        public void Dispose()
        {
            _channel.Dispose();
            _connection.Dispose();
        }
    }
}
