using BookWise.Application.Common.Interfaces;
using BookWise.Domain.Interfaces;
using MassTransit;
using Microsoft.Extensions.Logging;

namespace BookWise.Infrastructure.Messaging;

/// <summary>
/// Kafka consumer (MassTransit Rider) for Story 3 — Overdue Book Detection.
/// Listens to the "daily.overdue.check" topic.
/// </summary>
public class OverdueCheckConsumer : IConsumer<DailyOverdueCheckMessage>
{
    private readonly IBorrowingRepository _borrowingRepository;
    private readonly IEventPublisher _eventPublisher;
    private readonly ILogger<OverdueCheckConsumer> _logger;

    // Service Bus topic to publish overdue reminder events
    private const string OverdueReminderTopic = "overdue-reminder";

    public OverdueCheckConsumer(
        IBorrowingRepository borrowingRepository,
        IEventPublisher eventPublisher,
        ILogger<OverdueCheckConsumer> logger)
    {
        _borrowingRepository = borrowingRepository;
        _eventPublisher = eventPublisher;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<DailyOverdueCheckMessage> context)
    {
        _logger.LogInformation("Processing daily overdue check triggered at {TriggeredAt}",
            context.Message.TriggeredAt);

        // TODO (Story 3): Retrieve all overdue borrowing records that have not yet been notified.
        // Use IBorrowingRepository.GetOverdueRecordsAsync().

        // TODO (Story 3): For each overdue record, publish an OverdueReminderEvent
        // to Azure Service Bus (OverdueReminderTopic) so the Notification Service
        // can send a reminder email/SMS to the member.

        // TODO (Story 3): Mark each borrowing record as IsOverdueNotified = true
        // so the same member is not reminded again on subsequent runs.
        // Think about: what is the right order — notify first or update flag first?
        // What happens if the process crashes between the two steps?

        // TODO (Story 3): Consider whether to process records in a batch or one at a time.
        // Consider: Premium members may have a grace period — how would you handle that here?

        // TODO (Story 3): What should happen if publishing an event fails for one record?
        // Should processing stop? Continue with the rest? Both options have trade-offs.

        throw new NotImplementedException("Story 3 — implement OverdueCheckConsumer");
    }
}

/// <summary>
/// Message contract for the Kafka "daily.overdue.check" topic.
/// </summary>
public record DailyOverdueCheckMessage(DateTime TriggeredAt);
