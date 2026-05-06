using BookWise.Domain.Entities;

namespace BookWise.Domain.Interfaces;

public interface IBorrowingRepository
{
    Task<BorrowingRecord?> GetActiveByBookIdAsync(Guid bookId, CancellationToken cancellationToken = default);
    Task<BorrowingRecord?> GetActiveByBookAndMemberAsync(Guid bookId, Guid memberId, CancellationToken cancellationToken = default);
    Task<int> CountActiveBorrowingsByMemberAsync(Guid memberId, CancellationToken cancellationToken = default);
    Task<IEnumerable<BorrowingRecord>> GetOverdueRecordsAsync(CancellationToken cancellationToken = default);
    Task AddAsync(BorrowingRecord record, CancellationToken cancellationToken = default);
    Task UpdateAsync(BorrowingRecord record, CancellationToken cancellationToken = default);
}
