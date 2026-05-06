using BookWise.Application.Borrowings.DTOs;
using BookWise.Application.Common.Interfaces;
using BookWise.Domain.Entities;
using BookWise.Domain.Enums;
using BookWise.Domain.Interfaces;
using MediatR;

namespace BookWise.Application.Borrowings.Commands;

public record BorrowBookCommand(Guid BookId, Guid MemberId) : IRequest<BorrowingResultDto>;

public class BorrowBookCommandHandler : IRequestHandler<BorrowBookCommand, BorrowingResultDto>
{
    // Borrow limits per tier
    private const int BasicBorrowLimit = 3;
    private const int PremiumBorrowLimit = 10;

    // Loan durations per tier (days)
    private const int BasicLoanDays = 14;
    private const int PremiumLoanDays = 30;

    private readonly IBookRepository _bookRepository;
    private readonly IMemberRepository _memberRepository;
    private readonly IBorrowingRepository _borrowingRepository;
    private readonly IEventPublisher _eventPublisher;
    private readonly ICacheService _cacheService;

    public BorrowBookCommandHandler(
        IBookRepository bookRepository,
        IMemberRepository memberRepository,
        IBorrowingRepository borrowingRepository,
        IEventPublisher eventPublisher,
        ICacheService cacheService)
    {
        _bookRepository = bookRepository;
        _memberRepository = memberRepository;
        _borrowingRepository = borrowingRepository;
        _eventPublisher = eventPublisher;
        _cacheService = cacheService;
    }

    public async Task<BorrowingResultDto> Handle(
        BorrowBookCommand request,
        CancellationToken cancellationToken)
    {
        // TODO (Story 2): Load the book and validate it exists.
        // Throw a NotFoundException if not found.

        // TODO (Story 2): Load the member and validate they exist.

        // TODO (Story 2): Idempotency check — if the member already has an active
        // borrowing record for this book, return the existing record instead of creating a new one.

        // TODO (Story 2): Check the book is currently Available.
        // Return a meaningful error if it is not.

        // TODO (Story 2): Check whether the member has reached their borrowing limit
        // based on their MembershipTier. Use the constants above.

        // TODO (Story 2): Create a new BorrowingRecord.
        // Set DueDate based on MembershipTier using the loan duration constants above.

        // TODO (Story 2): Update Book.Status to Borrowed.

        // TODO (Story 2): Persist the borrowing record and the updated book status.
        // Think about: should these two writes be in a single transaction?

        // TODO (Story 2): Publish a "BookBorrowed" event to Azure Service Bus
        // so the Notification Service can send a confirmation to the member.
        // Think about: what happens if the publish fails after the DB write succeeds?

        // TODO (Story 2): Invalidate or update the cache entry for this book
        // so subsequent searches reflect the new Borrowed status.

        throw new NotImplementedException("Story 2 — implement BorrowBookCommandHandler");
    }
}
