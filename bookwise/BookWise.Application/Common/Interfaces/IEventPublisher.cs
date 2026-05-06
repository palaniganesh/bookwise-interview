namespace BookWise.Application.Common.Interfaces;

/// <summary>
/// Publishes domain events to Azure Service Bus.
/// Implementations live in BookWise.Infrastructure.
/// </summary>
public interface IEventPublisher
{
    Task PublishAsync<T>(string topicName, T message, CancellationToken cancellationToken = default)
        where T : class;
}
