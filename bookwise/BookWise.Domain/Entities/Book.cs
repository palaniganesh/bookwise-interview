using BookWise.Domain.Enums;

namespace BookWise.Domain.Entities;

public class Book
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string Genre { get; set; } = string.Empty;
    public string ISBN { get; set; } = string.Empty;

    /// <summary>
    /// Blob path to cover image. Use ICoverImageService to resolve the full URL.
    /// </summary>
    public string? CoverImageBlobPath { get; set; }

    public BookStatus Status { get; set; } = BookStatus.Available;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
