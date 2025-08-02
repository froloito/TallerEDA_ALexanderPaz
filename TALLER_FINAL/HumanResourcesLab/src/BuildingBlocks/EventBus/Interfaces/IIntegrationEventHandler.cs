using BuildingBlocks.Contracts.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BuildingBlocks.EventBus.Interfaces
{
    public interface IIntegrationEventHandler<in T> where T : IntegrationEvent
    {
        Task HandleAsync(T @event);
    }
}
