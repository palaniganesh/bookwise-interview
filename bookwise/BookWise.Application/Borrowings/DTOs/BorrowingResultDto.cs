namespace BookWise.Application.Borrowings.DTOs;

public class BorrowingResultDto
{
    public Guid BorrowingId { get; init; }
    public Guid BookId { get; init; }
    public string BookTitle { get; init; } = string.Empty;
    public DateTime BorrowedAt { get; init; }
    public DateTime DueDate { get; init; }
}
