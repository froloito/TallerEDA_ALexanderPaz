using BuildingBlocks.Contracts.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BuildingBlocks.EventBus.Interfaces
{
    public interface IEventBus
    {
        Task PublishAsync<T>(T @event) where T : IntegrationEvent;

        Task SubscribeAsync<T, THandler>()
            where T : IntegrationEvent
            where THandler : IIntegrationEventHandler<T>;
    }
}
