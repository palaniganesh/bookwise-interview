using BookWise.Domain.Entities;
using BookWise.Domain.Interfaces;
using BookWise.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BookWise.Infrastructure.Repositories;

public class BorrowingRepository : IBorrowingRepository
{
    private readonly BookWiseDbContext _context;

    public BorrowingRepository(BookWiseDbContext context)
    {
        _context = context;
    }

    public async Task<BorrowingRecord?> GetActiveByBookIdAsync(
        Guid bookId, CancellationToken cancellationToken = default)
        => await _context.BorrowingRecords
            .Include(r => r.Book)
            .Include(r => r.Member)
            .FirstOrDefaultAsync(r => r.BookId == bookId && r.ReturnedAt == null, cancellationToken);

    public async Task<BorrowingRecord?> GetActiveByBookAndMemberAsync(
        Guid bookId, Guid memberId, CancellationToken cancellationToken = default)
        => await _context.BorrowingRecords
            .FirstOrDefaultAsync(r => r.BookId == bookId
                                   && r.MemberId == memberId
                                   && r.ReturnedAt == null, cancellationToken);

    public async Task<int> CountActiveBorrowingsByMemberAsync(
        Guid memberId, CancellationToken cancellationToken = default)
        => await _context.BorrowingRecords
            .CountAsync(r => r.MemberId == memberId && r.ReturnedAt == null, cancellationToken);

    public async Task<IEnumerable<BorrowingRecord>> GetOverdueRecordsAsync(
        CancellationToken cancellationToken = default)
        => await _context.BorrowingRecords
            .Include(r => r.Member)
            .Include(r => r.Book)
            .Where(r => r.ReturnedAt == null
                     && r.DueDate < DateTime.UtcNow
                     && !r.IsOverdueNotified)
            .ToListAsync(cancellationToken);

    public async Task AddAsync(BorrowingRecord record, CancellationToken cancellationToken = default)
    {
        await _context.BorrowingRecords.AddAsync(record, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(BorrowingRecord record, CancellationToken cancellationToken = default)
    {
        _context.BorrowingRecords.Update(record);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
