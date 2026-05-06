using BookWise.Domain.Entities;
using BookWise.Domain.Interfaces;
using BookWise.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BookWise.Infrastructure.Repositories;

public class MemberRepository : IMemberRepository
{
    private readonly BookWiseDbContext _context;

    public MemberRepository(BookWiseDbContext context)
    {
        _context = context;
    }

    public async Task<Member?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => await _context.Members.FirstOrDefaultAsync(m => m.Id == id, cancellationToken);
}
