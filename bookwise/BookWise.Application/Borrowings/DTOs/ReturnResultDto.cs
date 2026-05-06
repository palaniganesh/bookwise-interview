namespace BookWise.Application.Borrowings.DTOs;

public class ReturnResultDto
{
    public Guid BorrowingId { get; init; }
    public Guid BookId { get; init; }
    public DateTime ReturnedAt { get; init; }
    public bool ReturnedOnTime { get; init; }
}
