using System.Text.Json;
using Azure.Messaging.ServiceBus;
using BookWise.Application.Common.Interfaces;
using Microsoft.Extensions.Logging;

namespace BookWise.Infrastructure.Messaging;

public class ServiceBusEventPublisher : IEventPublisher, IAsyncDisposable
{
    private readonly ServiceBusClient _client;
    private readonly ILogger<ServiceBusEventPublisher> _logger;

    public ServiceBusEventPublisher(ServiceBusClient client, ILogger<ServiceBusEventPublisher> logger)
    {
        _client = client;
        _logger = logger;
    }

    public async Task PublishAsync<T>(string topicName, T message, CancellationToken cancellationToken = default)
        where T : class
    {
        await using var sender = _client.CreateSender(topicName);

        var body = JsonSerializer.Serialize(message);
        var sbMessage = new ServiceBusMessage(body)
        {
            ContentType = "application/json",
            MessageId = Guid.NewGuid().ToString()
        };

        _logger.LogInformation("Publishing event {EventType} to topic {Topic}", typeof(T).Name, topicName);
        await sender.SendMessageAsync(sbMessage, cancellationToken);
    }

    public async ValueTask DisposeAsync() => await _client.DisposeAsync();
}
