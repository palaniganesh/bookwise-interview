using BookWise.Application.Borrowings.Commands;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookWise.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BorrowingsController : ControllerBase
{
    private readonly IMediator _mediator;

    public BorrowingsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Borrow a book. Idempotent — safe to call more than once for the same book/member pair.
    /// </summary>
    [HttpPost("borrow")]
    public async Task<IActionResult> Borrow(
        [FromBody] BorrowRequest request,
        CancellationToken cancellationToken)
    {
        // TODO: Extract MemberId from the JWT claims (sub or custom claim).
        // For now, it is taken from the request body to keep the scaffold simple.
        var result = await _mediator.Send(
            new BorrowBookCommand(request.BookId, request.MemberId),
            cancellationToken);

        return Ok(result);
    }

    /// <summary>
    /// Return a borrowed book.
    /// </summary>
    [HttpPost("return")]
    public async Task<IActionResult> Return(
        [FromBody] ReturnRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new ReturnBookCommand(request.BookId, request.MemberId),
            cancellationToken);

        return Ok(result);
    }
}

public record BorrowRequest(Guid BookId, Guid MemberId);
public record ReturnRequest(Guid BookId, Guid MemberId);
