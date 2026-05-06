using BookWise.Domain.Entities;

namespace BookWise.Domain.Interfaces;

public interface IBookRepository
{
    Task<Book?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<(IEnumerable<Book> Items, int TotalCount)> SearchAsync(
        string? searchTerm,
        string? genre,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);
    Task UpdateAsync(Book book, CancellationToken cancellationToken = default);
}
