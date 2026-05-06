using BookWise.Application.Borrowings.DTOs;
using BookWise.Application.Common.Interfaces;
using BookWise.Domain.Enums;
using BookWise.Domain.Interfaces;
using MediatR;

namespace BookWise.Application.Borrowings.Commands;

public record ReturnBookCommand(Guid BookId, Guid MemberId) : IRequest<ReturnResultDto>;

public class ReturnBookCommandHandler : IRequestHandler<ReturnBookCommand, ReturnResultDto>
{
    private readonly IBookRepository _bookRepository;
    private readonly IBorrowingRepository _borrowingRepository;
    private readonly IEventPublisher _eventPublisher;
    private readonly ICacheService _cacheService;

    public ReturnBookCommandHandler(
        IBookRepository bookRepository,
        IBorrowingRepository borrowingRepository,
        IEventPublisher eventPublisher,
        ICacheService cacheService)
    {
        _bookRepository = bookRepository;
        _borrowingRepository = borrowingRepository;
        _eventPublisher = eventPublisher;
        _cacheService = cacheService;
    }

    public async Task<ReturnResultDto> Handle(
        ReturnBookCommand request,
        CancellationToken cancellationToken)
    {
        // TODO (Story 4): Find the active borrowing record for this book+member combination.
        // Return a meaningful error if no active borrowing is found for this member.

        // TODO (Story 4): Close the borrowing record — set ReturnedAt to UtcNow.

        // TODO (Story 4): Update Book.Status back to Available.

        // TODO (Story 4): Persist the changes.

        // TODO (Story 4): Publish a "BookReturned" event to Azure Service Bus.
        // The Notification Service will check if any member has reserved this book.

        // TODO (Story 4): Invalidate the cache entry for this book.

        // TODO (Story 4): Return ReturnResultDto including whether the return was on time.

        throw new NotImplementedException("Story 4 — implement ReturnBookCommandHandler");
    }
}
