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

        throw new NotImplementedException("Story 4 — implement ReturnBookCommandHandler");
    }
}
