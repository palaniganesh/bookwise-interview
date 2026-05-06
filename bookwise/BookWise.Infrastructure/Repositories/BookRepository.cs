using BookWise.Domain.Entities;
using BookWise.Domain.Interfaces;
using BookWise.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BookWise.Infrastructure.Repositories;

public class BookRepository : IBookRepository
{
    private readonly BookWiseDbContext _context;

    public BookRepository(BookWiseDbContext context)
    {
        _context = context;
    }

    public async Task<Book?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => await _context.Books.FirstOrDefaultAsync(b => b.Id == id, cancellationToken);

    public async Task<(IEnumerable<Book> Items, int TotalCount)> SearchAsync(
        string? searchTerm,
        string? genre,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Books.AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.ToLower();
            query = query.Where(b =>
                b.Title.ToLower().Contains(term) ||
                b.Author.ToLower().Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(genre))
            query = query.Where(b => b.Genre.ToLower() == genre.ToLower());

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(b => b.Title)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task UpdateAsync(Book book, CancellationToken cancellationToken = default)
    {
        book.UpdatedAt = DateTime.UtcNow;
        _context.Books.Update(book);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
