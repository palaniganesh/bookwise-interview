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
        throw new NotImplementedException("Story 2 — implement BorrowBookCommandHandler");
    }
}
