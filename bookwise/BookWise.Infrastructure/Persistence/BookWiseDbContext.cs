using BookWise.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BookWise.Infrastructure.Persistence;

public class BookWiseDbContext : DbContext
{
    public BookWiseDbContext(DbContextOptions<BookWiseDbContext> options) : base(options) { }

    public DbSet<Book> Books => Set<Book>();
    public DbSet<Member> Members => Set<Member>();
    public DbSet<BorrowingRecord> BorrowingRecords => Set<BorrowingRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(BookWiseDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
