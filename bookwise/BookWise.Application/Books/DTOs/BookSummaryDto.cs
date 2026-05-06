using BookWise.Domain.Enums;

namespace BookWise.Application.Books.DTOs;

public class BookSummaryDto
{
    public Guid Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Author { get; init; } = string.Empty;
    public string Genre { get; init; } = string.Empty;
    public string? CoverImageUrl { get; init; }
    public BookStatus Status { get; init; }
}
