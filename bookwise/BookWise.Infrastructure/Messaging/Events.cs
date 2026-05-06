namespace BookWise.Infrastructure.Messaging;

/// <summary>Published to Service Bus when a member successfully borrows a book.</summary>
public record BookBorrowedEvent(
    Guid BorrowingId,
    Guid BookId,
    string BookTitle,
    Guid MemberId,
    string MemberEmail,
    DateTime BorrowedAt,
    DateTime DueDate);

/// <summary>Published to Service Bus when a member returns a book.</summary>
public record BookReturnedEvent(
    Guid BorrowingId,
    Guid BookId,
    Guid MemberId,
    DateTime ReturnedAt,
    bool ReturnedOnTime);

/// <summary>Published to Service Bus for each overdue borrowing detected by the Kafka consumer.</summary>
public record OverdueReminderEvent(
    Guid BorrowingId,
    Guid BookId,
    string BookTitle,
    Guid MemberId,
    string MemberEmail,
    DateTime DueDate);
